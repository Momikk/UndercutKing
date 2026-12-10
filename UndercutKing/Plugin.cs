using Dalamud.Game.Command;
using Dalamud.Game.Network.Structures;
using KamiToolKit;
using Dalamud.IoC;
using Dalamud.Plugin;
using Dalamud.Plugin.Services;

namespace UndercutKing;

public sealed class Plugin : IAsyncDalamudPlugin
{
    [PluginService] internal static IDalamudPluginInterface Interface { get; private set; } = null!;
    [PluginService] internal static ICommandManager Commands { get; private set; } = null!;
    [PluginService] internal static IFramework Framework { get; private set; } = null!;
    [PluginService] internal static IGameGui GameGui { get; private set; } = null!;
    [PluginService] internal static IPluginLog Log { get; private set; } = null!;
    [PluginService] internal static IGameInteropProvider Interop { get; private set; } = null!;
    [PluginService] internal static IObjectTable Objects { get; private set; } = null!;
    [PluginService] internal static IPlayerState Player { get; private set; } = null!;
    [PluginService] internal static IClientState ClientState { get; private set; } = null!;
    [PluginService] internal static IAddonLifecycle Addons { get; private set; } = null!;
    [PluginService] internal static IMarketBoard MarketBoard { get; private set; } = null!;
    [PluginService] internal static ICondition Conditions { get; private set; } = null!;
    [PluginService] internal static IDataManager Data { get; private set; } = null!;
    [PluginService] internal static IDtrBar DtrBar { get; private set; } = null!;
    public Configuration Config { get; }
    internal MarketPrices Prices { get; }
    internal NativeReader Reader { get; }
    internal RetainerSnapshot? Active { get; private set; }
    internal IReadOnlySet<uint> BagItems { get; private set; } = new HashSet<uint>();
    private Highlighter? highlighter;
    private BagOverlay? bagOverlay;
    private readonly BackgroundFrameLimiter backgroundFrameLimiter;
    private readonly MarketSearchRecovery marketSearchRecovery;
    internal bool IsMarketSearchRecovering(uint item) => marketSearchRecovery.IsRecovering(item);
    private NativeSettingsWindow? main;
    private bool nativeUiStarted;
    private bool nativeCallbacksRegistered;
    private readonly NativeUiStartup nativeUiStartup;
    private DtrCounter? dtrCounter;
    private readonly UndercutIpc ipc;
    private DateTimeOffset nextTick;
    private DateTimeOffset nextSave;
    private ulong characterId;
    private bool dirty;
    private bool disposed;

    public Plugin()
    {
        Config = Interface.GetPluginConfig() as Configuration ?? new();
        if (Config.Version < 2)
        {
            Config.FreshMinutes = 2 * 24 * 60;
            Config.Version = 2;
            Interface.SavePluginConfig(Config);
        }
        Config.FreshMinutes = Math.Clamp(Config.FreshMinutes, 1, 30 * 24 * 60);
        if (Config.Version < 3)
        {
            if (Config.AutomaticRefreshMinutes == 5) Config.AutomaticRefreshMinutes = 15;
            Config.Version = 3;
            Interface.SavePluginConfig(Config);
        }
        Config.AutomaticRefreshMinutes = Math.Clamp(Config.AutomaticRefreshMinutes, 1, 60);
        Config.BackgroundFps = FramePacer.ClampFps(Config.BackgroundFps);
        if (!Enum.IsDefined(Config.HighlightTheme)) Config.HighlightTheme = HighlightTheme.Auto;
        Prices = new();
        Reader = new(Prices, Config);
        marketSearchRecovery = new(Config, Reader);
        Reader.SnapshotReady += MenuSnapshot;
        MarketBoard.OfferingsReceived += Receive;
        ipc = new(this);
        Framework.Update += Tick;
        backgroundFrameLimiter = new(Config);
        nativeUiStartup = new(
            token => Framework.Run(() => NativeUiStartup.IsReady(
                Interface.InstalledPlugins.Any(p => p.InternalName == "DailyRoutines" && p.IsLoaded),
                Commands.Commands.Keys), token),
            InitializeNativeUiAsync,
            reason => Log.Information("UndercutKing native UI startup released: {Reason}", reason),
            ex => Log.Error(ex, "UndercutKing deferred native UI initialization failed"));
        Log.Information("UndercutKing loaded: menu-based retainer capture, market hook={Market}", Reader.MarketHookReady);
    }

    public Task LoadAsync(CancellationToken cancellationToken)
    {
        nativeUiStartup.Start(Interface.Reason == PluginLoadReason.Boot, cancellationToken);
        return Task.CompletedTask;
    }

    private async Task InitializeNativeUiAsync(CancellationToken token)
    {
        token.ThrowIfCancellationRequested();
        if (disposed) return;
        nativeUiStarted = true;
        // The startup worker prepares the toolkit off the game thread. The toolkit
        // schedules its native close callback separately.
        await KamiToolKitLibrary.InitializeAsync(Interface, cancellationToken: token).ConfigureAwait(false);
        await Framework.Run(() =>
        {
            token.ThrowIfCancellationRequested();
            if (disposed) return;
            main = new NativeSettingsWindow(this)
            {
                InternalName = "UndercutKingSettings", Title = "压价之王 UndercutKing", Size = new(760, 460),
            };
            highlighter = new(this);
            bagOverlay = new(this);
            dtrCounter = new(this, Open);
            // Cleanup also handles a registration failure partway through this block.
            nativeCallbacksRegistered = true;
            Commands.AddHandler("/undercutking", new CommandInfo(OnCommand) { HelpMessage = "打开压价之王设置与价格状态。" });
            Commands.AddHandler("/uking", new CommandInfo(OnCommand) { HelpMessage = "打开压价之王。" });
            Interface.UiBuilder.OpenMainUi += Open;
            Interface.UiBuilder.OpenConfigUi += Open;
            Log.Information("UndercutKing native UI initialization completed");
        }, token);
    }

    private void Open() => QueueWindow(false);
    private void OnCommand(string command, string args) => QueueWindow(true);
    private void QueueWindow(bool toggle) => _ = Framework.Run(() =>
    {
        if (disposed || main == null) return;
        if (toggle && main.IsOpen && !main.IsClosing) main.Close(); else main.RequestOpen();
    });
    private void Receive(IMarketBoardCurrentOfferings offerings) => Prices.Receive(offerings);
    internal HighlightStatus Status(RetainerSnapshot snapshot, Listing listing) => PriceRules.Evaluate(listing,
        Prices.Get(snapshot.WorldId, listing.ItemId), DateTimeOffset.UtcNow, Config.FreshMinutes);
    internal void Save() { Interface.SavePluginConfig(Config); dirty = false; }

    private void StoreSnapshot(RetainerSnapshot captured)
    {
        var old = Config.Retainers.FirstOrDefault(x => x.CharacterId == captured.CharacterId && x.RetainerId == captured.RetainerId);
        if (old != null && old.Listings.SequenceEqual(captured.Listings) && old.Name == captured.Name && old.WorldId == captured.WorldId) return;
        if (old != null) Config.Retainers.Remove(old);
        Config.Retainers.Add(captured);
        dirty = true;
    }

    private void MenuSnapshot(RetainerSnapshot captured)
    {
        if (disposed || captured.CharacterId != Player.ContentId) return;
        StoreSnapshot(captured);
        if (dirty) Save();
        dtrCounter?.Update(); // commit before the game returns to RetainerList
    }

    internal void Refresh()
    {
        foreach (var snapshot in Config.Retainers.Where(x => x.CharacterId == Player.ContentId))
            foreach (var item in snapshot.Listings.Where(x => x.IsForSale).Select(x => x.ItemId).Distinct())
                Prices.Queue(snapshot.WorldId, item, true, Config.AutomaticRefreshMinutes);
    }

    private void Tick(IFramework _)
    {
        if (disposed || DateTimeOffset.UtcNow < nextTick) return;
        nextTick = DateTimeOffset.UtcNow.AddMilliseconds(250);
        try
        {
            main?.TickPendingOpen();
            var id = Player.ContentId;
            if (id != characterId)
            {
                ipc.Clear();
                highlighter?.Restore();
                Reader.Reset();
                Active = null;
                BagItems = new HashSet<uint>();
                characterId = id;
            }
            if (id == 0) { ipc.Clear(); Active = null; Prices.Watch([], false); dtrCounter?.Update(); return; }
            var owners = Reader.Owners();
            Prices.SetOwners(owners.Select(x => x.Id).Concat(Config.Retainers.Where(x => x.CharacterId == id).Select(x => x.RetainerId)),
                owners.Select(x => x.Name).Concat(Config.Retainers.Where(x => x.CharacterId == id).Select(x => x.Name)));
            var captured = Reader.Capture(id);
            Active = Reader.ForSaleList(captured); // only live UI-mapped rows may be highlighted
            BagItems = Config.BagMatchHighlight && (captured != null || NativeReader.RetainerListVisible())
                ? Reader.BagItems() ?? new HashSet<uint>() : new HashSet<uint>();
            if (captured != null) StoreSnapshot(captured);
            Prices.Watch(Config.Retainers.Where(x => x.CharacterId == id)
                .SelectMany(x => x.Listings.Where(item => item.IsForSale).Select(item => (x.WorldId, item.ItemId))), Config.AutomaticPriceCheck && Config.UseMarketPush, Config.AutomaticPriceCheck);
            ipc.Publish(id, owners);
            if (ipc.TakeRefresh(id)) Refresh();
            if (Config.AutomaticPriceCheck)
                foreach (var snapshot in Config.Retainers.Where(x => x.CharacterId == id))
                    foreach (var item in snapshot.Listings.Where(x => x.IsForSale).Select(x => x.ItemId).Distinct())
                        Prices.Queue(snapshot.WorldId, item, false, Prices.PushConnected ? Config.AutomaticRefreshMinutes : Math.Min(5, Config.AutomaticRefreshMinutes));
            if (dirty && DateTimeOffset.UtcNow >= nextSave)
            {
                Save();
                nextSave = DateTimeOffset.UtcNow.AddSeconds(5);
            }
            dtrCounter?.Update();
        }
        catch (Exception ex)
        {
            ipc.Clear();
            Active = null;
            BagItems = new HashSet<uint>();
            nextTick = DateTimeOffset.UtcNow.AddSeconds(10);
            Log.Error(ex, "UndercutKing snapshot update failed");
        }
    }

    public async ValueTask DisposeAsync()
    {
        disposed = true;
        await nativeUiStartup.DisposeAsync();
        await Framework.Run(() =>
        {
            Framework.Update -= Tick;
            ipc.Dispose();
            Reader.SnapshotReady -= MenuSnapshot;
            backgroundFrameLimiter.Dispose();
            marketSearchRecovery.Dispose();
            MarketBoard.OfferingsReceived -= Receive;
            highlighter?.Dispose();
            bagOverlay?.Dispose();
            dtrCounter?.Dispose();
            Reader.Dispose();
            Prices.Dispose();
            if (nativeCallbacksRegistered)
            {
                Interface.UiBuilder.OpenMainUi -= Open;
                Interface.UiBuilder.OpenConfigUi -= Open;
                Commands.RemoveHandler("/undercutking");
                Commands.RemoveHandler("/uking");
                nativeCallbacksRegistered = false;
            }
            Save();
            main?.Close();
        });
        if (main != null) await main.DisposeAsync().ConfigureAwait(false);
        if (nativeUiStarted) await KamiToolKitLibrary.DisposeAsync().ConfigureAwait(false);
    }
}
