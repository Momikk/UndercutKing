using System.Diagnostics;
using System.Runtime.InteropServices;
using Dalamud.Game.ClientState.Conditions;
using Dalamud.Plugin.Services;
using GameFramework = FFXIVClientStructs.FFXIV.Client.System.Framework.Framework;
using RenderManager = FFXIVClientStructs.FFXIV.Client.Graphics.Render.Manager;

namespace UndercutKing;

internal sealed class BackgroundFrameLimiter : IDisposable
{
    private readonly Configuration config;
    private readonly FramePacer pacer = new(Stopwatch.GetTimestamp, Thread.Sleep, Stopwatch.Frequency);
    private readonly Func<bool> isForeground = IsForeground;
    private readonly MinimizedScene scene = new();
    private bool sceneUnavailable;

    internal BackgroundFrameLimiter(Configuration config)
    {
        this.config = config;
        Plugin.Framework.Update += Update;
    }

    private void Update(IFramework _)
    {
        pacer.Update(config.LimitBackgroundFps, config.BackgroundFps, isForeground);
        var enabled = config.Pause3DWhenMinimized && !sceneUnavailable;
        if (!enabled && !scene.HasRequest) return;
        try
        {
            SetPaused(enabled && ShouldPauseScene());
        }
        catch (Exception ex)
        {
            if (!sceneUnavailable) Plugin.Log.Error(ex, "Could not control minimized scene rendering");
            sceneUnavailable = true;
        }
    }

    private static unsafe bool ShouldPauseScene()
    {
        var framework = GameFramework.Instance();
        if (framework == null || framework->GameWindow == null) return false;
        var window = framework->GameWindow->WindowHandle;
        if (window == 0 || GetWindowThreadProcessId(window, out var pid) == 0 || pid != Environment.ProcessId) return false;
        // DR's tray mode hides the real game window without setting WS_MINIMIZE.
        return MinimizedScene.ShouldPause(IsIconic(window), IsWindowVisible(window), IsForeground(),
            Plugin.ClientState.IsLoggedIn && Plugin.Objects.LocalPlayer != null,
            Plugin.Conditions[ConditionFlag.BetweenAreas] || Plugin.Conditions[ConditionFlag.BetweenAreas51] ||
            Plugin.Conditions[ConditionFlag.LoggingOut]);
    }

    private unsafe void SetPaused(bool pause)
    {
        if (!pause && !scene.HasRequest) return;
        var manager = RenderManager.Instance();
        if (manager == null) return;
        var wasPaused = scene.HasRequest;
        scene.Apply((nint)manager, ref manager->Is3DRenderingDisabled, pause, OtherRenderRequests);
        if (wasPaused != scene.HasRequest)
            Plugin.Log.Debug("UndercutKing minimized scene pause active={Active}", scene.HasRequest);
    }

    private static bool OtherRenderRequests()
    {
        const string key = "ECommons.RenderDisableRequests";
        try
        {
            if (!Plugin.Interface.TryGetData<HashSet<uint>>(key, out var requests)) return false;
            try { return requests.Count > 0; }
            finally { Plugin.Interface.RelinquishData(key); }
        }
        catch (Exception ex)
        {
            // A failed optional lookup must not leave our own pause active.
            Plugin.Log.Warning(ex, "Could not read the ECommons render requests during scene restoration");
            return false;
        }
    }

    private static bool IsForeground()
    {
        var window = GetForegroundWindow();
        // Unknown focus fails open rather than throttling a possibly active game.
        if (window == 0 || GetWindowThreadProcessId(window, out var processId) == 0) return true;
        return processId == (uint)Environment.ProcessId;
    }

    public void Dispose()
    {
        Plugin.Framework.Update -= Update;
        try { SetPaused(false); }
        catch (Exception ex) { Plugin.Log.Error(ex, "Could not restore the scene during unload"); }
    }

    [DllImport("user32.dll")]
    private static extern bool IsIconic(nint window);
    [DllImport("user32.dll")]
    private static extern bool IsWindowVisible(nint window);

    [DllImport("user32.dll")]
    private static extern nint GetForegroundWindow();
    [DllImport("user32.dll")]
    private static extern uint GetWindowThreadProcessId(nint window, out uint processId);
}
