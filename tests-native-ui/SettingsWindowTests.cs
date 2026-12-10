using System.Collections;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using FFXIVClientStructs.FFXIV.Component.GUI;
using KamiToolKit.Core.Primitives;

internal static class SettingsWindowTests
{
    private const BindingFlags Instance = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;

    internal static unsafe void Run()
    {
        var assembly = Assembly.Load("UndercutKing");
        var pluginType = assembly.GetType("UndercutKing.Plugin", throwOnError: true)!;
        var settingsType = assembly.GetType("UndercutKing.NativeSettingsWindow", throwOnError: true)!;
        var plugin = RuntimeHelpers.GetUninitializedObject(pluginType);
        var settings = (NativeAddon)settingsType.GetConstructor(Instance, binder: null, [pluginType], modifiers: null)!
            .Invoke([plugin]);
        GC.SuppressFinalize(settings);
        const BindingFlags privateInstance = BindingFlags.Instance | BindingFlags.NonPublic;
        var setAllocation = typeof(NativeAddon).GetProperty("InternalAddon", privateInstance)!;
        var setClosing = typeof(NativeAddon).GetProperty("IsClosing")!;
        var pendingOpen = settingsType.GetField("pendingOpen", privateInstance)!;
        var requestOpen = settingsType.GetMethod("RequestOpen", privateInstance)!;
        var tickPendingOpen = settingsType.GetMethod("TickPendingOpen", privateInstance)!;
        var close = settingsType.GetMethod("Close", Instance | BindingFlags.DeclaredOnly)!;

        AtkUnitBase allocation = default;
        setAllocation.SetValue(settings, Pointer.Box(&allocation, typeof(AtkUnitBase*)));
        setClosing.SetValue(settings, true);
        requestOpen.Invoke(settings, null);
        tickPendingOpen.Invoke(settings, null);
        Check.That(settings.IsAllocated && Equals(pendingOpen.GetValue(settings), true),
            "A reopen stays queued while the previous settings allocation is closing");

        close.Invoke(settings, null);
        Check.That(settings.IsAllocated && Equals(pendingOpen.GetValue(settings), false),
            "An explicit repeat close cancels the queued reopen without re-closing the old allocation");

        // Only native-less lists and references are populated. OnFinalize executes the real
        // managed cleanup, but the owned root list is empty so no node disposal calls the game.
        var collections = new[] { "panels", "checks", "numbers", "themes", "legend" }.Select(name =>
        {
            var field = settingsType.GetField(name, privateInstance)!;
            var list = (IList)field.GetValue(settings)!;
            var element = field.FieldType.GetGenericArguments()[0];
            list.Add(element.IsValueType ? Activator.CreateInstance(element) : null);
            return list;
        }).ToArray();
        var references = new[] { "network", "tabs", "freshnessInput" }
            .Select(name => settingsType.GetField(name, privateInstance)!).ToArray();
        foreach (var field in references)
        {
            var placeholder = RuntimeHelpers.GetUninitializedObject(field.FieldType);
            GC.SuppressFinalize(placeholder);
            field.SetValue(settings, placeholder);
        }
        settingsType.GetMethod("OnFinalize", privateInstance)!
            .Invoke(settings, [Pointer.Box((AtkUnitBase*)null, typeof(AtkUnitBase*))]);
        Check.That(collections.All(list => list.Count == 0) && references.All(field => field.GetValue(settings) == null),
            "Finalizing settings clears old pane, control, and callback bindings");

        var repository = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "../../../.."));
        var source = File.ReadAllText(Path.Combine(repository, "UndercutKing", "NativeSettingsWindow.cs"));
        Check.That(source.Contains("CloseButtonNode.OnClick = Close", StringComparison.Ordinal),
            "The title-bar close button takes the cancellation-aware settings close path");
        // Source-boundary checks avoid constructing real game controls in this offline suite.
        var checkStart = source.IndexOf("private void Check(", StringComparison.Ordinal);
        var checkEnd = source.IndexOf("private void Number(", checkStart, StringComparison.Ordinal);
        var checkbox = source[checkStart..checkEnd];
        Check.That(Regex.IsMatch(checkbox, @"new\s+CheckboxNode\s*\{[^}]*String\s*=\s*""""[^}]*Size\s*=\s*new\(26,\s*26\)") &&
            Regex.IsMatch(checkbox, @"new\s+TextNode\s*\{[^}]*String\s*=\s*label[^}]*Size\s*=\s*new\(panelWidth\s*-\s*32,\s*28\)") &&
            checkbox.Contains("text.AttachNode(panel)", StringComparison.Ordinal) &&
            !Regex.IsMatch(checkbox, @"\b(?:DisableAutoResize|TruncateText)\b"),
            "The visible label uses a separate fixed-size text node and avoids the checkbox label resize flags");
        Check.That(checkbox.Contains("OnChecked = Apply", StringComparison.Ordinal) &&
            Regex.IsMatch(checkbox, @"text\.AddEvent\(AtkEventType\.MouseClick,\s*\(\)\s*=>\s*\{\s*var value = !read\(\);\s*node\.SetValueSilent\(value\);\s*Apply\(value\);\s*\}\)"),
            "The settings label click silently updates the checkbox and calls the shared configuration action once");
        var syncStart = source.IndexOf("private void SyncControls()", StringComparison.Ordinal);
        var syncEnd = source.IndexOf("private void RefreshLegend()", syncStart, StringComparison.Ordinal);
        var sync = source.AsSpan(syncStart, syncEnd - syncStart).ToString();
        Check.That(Regex.Matches(sync, @"\.SetValueSilent\(").Count >= 3 &&
            !Regex.IsMatch(sync, @"\.(?:IsChecked|Value|SelectedOption)\s*=(?!=)"),
            "Periodic settings synchronization does not invoke checkbox, numeric, or dropdown callbacks");
    }
}
