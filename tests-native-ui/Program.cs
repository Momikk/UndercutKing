using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.Loader;
using FFXIVClientStructs.FFXIV.Component.GUI;
using KamiToolKit.Core.Primitives;
using KamiToolKit.UI.Nodes.Components;

AssemblyLoadContext.Default.Resolving += (_, name) =>
{
    var dalamudHome = Environment.GetEnvironmentVariable("DALAMUD_HOME");
    var data = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
    foreach (var directory in new[] { dalamudHome, Path.Combine(data, "XIVLauncherCN", "addon", "Hooks", "dev"),
                 Path.Combine(data, "XIVLauncher", "addon", "Hooks", "dev") })
    {
        if (string.IsNullOrWhiteSpace(directory)) continue;
        var path = Path.Combine(directory, name.Name + ".dll");
        if (File.Exists(path)) return AssemblyLoadContext.Default.LoadFromAssemblyPath(path);
    }
    return null;
};

RunTitles();
SettingsWindowTests.Run();
await NativeReleaseTests.RunAsync();

[MethodImpl(MethodImplOptions.NoInlining)]
static unsafe void RunTitles()
{
    const BindingFlags flags = BindingFlags.Instance | BindingFlags.NonPublic;
    Check.That(typeof(NativeAddon).Assembly.GetName().Name == "UndercutKing.KamiToolKit",
        "Native UI dependency remains isolated from other plugins");
    var addon = (NativeAddon)RuntimeHelpers.GetUninitializedObject(typeof(NativeAddon));
    GC.SuppressFinalize(addon);
    var setWindow = typeof(NativeAddon).GetProperty("WindowNode", flags)!;
    var setAllocation = typeof(NativeAddon).GetProperty("InternalAddon", flags)!;

    // The test wrapper overrides the title write; it never allocates or touches game nodes.
    TrackingWindow NewWindow()
    {
        var window = (TrackingWindow)RuntimeHelpers.GetUninitializedObject(typeof(TrackingWindow));
        GC.SuppressFinalize(window);
        return window;
    }

    var oldWindow = NewWindow();
    setWindow.SetValue(addon, oldWindow);
    addon.Title = "压价之王";
    addon.Subtitle = "市场数据";
    Check.That(oldWindow.Calls == 0 && addon.Title.ToString() == "压价之王"
        && addon.Subtitle?.ToString() == "市场数据", "Unallocated windows cache both titles without touching stale nodes");

    AtkUnitBase allocation = default;
    setAllocation.SetValue(addon, Pointer.Box(&allocation, typeof(AtkUnitBase*)));
    addon.Title = "当前设置";
    addon.Subtitle = "雇员提示";
    Check.That(oldWindow.Calls == 2, "Open windows update both titles immediately");

    var closing = typeof(NativeAddon).GetProperty("IsClosing")!;
    closing.SetValue(addon, true);
    addon.Title = "关闭过渡";
    addon.Subtitle = "仍分配";
    Check.That(oldWindow.Calls == 2 && addon.Title.ToString() == "关闭过渡"
        && addon.Subtitle?.ToString() == "仍分配", "Titles changed during close remain cached");

    closing.SetValue(addon, false);
    var finalized = typeof(NativeAddon).GetField("isFinalized", flags)!;
    finalized.SetValue(addon, true);
    addon.Title = "下次打开";
    addon.Subtitle = "已终结";
    Check.That(oldWindow.Calls == 2 && addon.Title.ToString() == "下次打开"
        && addon.Subtitle?.ToString() == "已终结", "Finalized windows cache titles until the native destructor runs");

    setAllocation.SetValue(addon, Pointer.Box((AtkUnitBase*)null, typeof(AtkUnitBase*)));
    setWindow.SetValue(addon, null);
    addon.Title = "再次打开";
    addon.Subtitle = "背包提示";
    Check.That(oldWindow.Calls == 2 && addon.Title.ToString() == "再次打开"
        && addon.Subtitle?.ToString() == "背包提示", "The released allocation is never used for a title write");

    var reopened = NewWindow();
    setWindow.SetValue(addon, reopened);
    setAllocation.SetValue(addon, Pointer.Box(&allocation, typeof(AtkUnitBase*)));
    finalized.SetValue(addon, false);
    addon.Title = "再次打开";
    addon.Subtitle = "背包提示";
    Check.That(reopened.Calls == 2 && reopened.LastTitle == "再次打开" && reopened.LastSubtitle == "背包提示"
        && oldWindow.Calls == 2, "Reopened windows send titles only to their own nodes");
}

sealed class TrackingWindow : WindowNode
{
    internal int Calls;
    internal string? LastTitle;
    internal string? LastSubtitle;

    public override void SetTitle(string title, string? subtitle = null)
    {
        Calls++;
        LastTitle = title;
        LastSubtitle = subtitle;
    }
}

internal static class Check
{
    internal static void That(bool value, string message)
    {
        if (!value) throw new Exception(message);
        Console.WriteLine("PASS: " + message);
    }
}
