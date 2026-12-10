using System.Reflection;
using KamiToolKit.Core.Primitives;

internal static class NativeReleaseTests
{
    internal static async Task RunAsync()
    {
        var closeAndWait = typeof(NativeAddon).GetMethod("CloseAndWaitForReleaseAsync",
            BindingFlags.Static | BindingFlags.NonPublic)!
            .CreateDelegate<Func<Func<Task>, Func<Task<bool>>, Func<Task>, Task>>();
        var timeline = new List<string>();
        var firstFrame = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var lastFrame = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var awaitingLastFrame = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var frames = new Queue<Task>([firstFrame.Task, lastFrame.Task]);
        var allocations = new Queue<bool>([true, true, false]);

        // The close and allocation checks complete inline, as they can on the framework thread.
        var release = closeAndWait(
            () => { timeline.Add("close"); return Task.CompletedTask; },
            () => { timeline.Add("check"); return Task.FromResult(allocations.Dequeue()); },
            () =>
            {
                timeline.Add("frame");
                var frame = frames.Dequeue();
                if (frames.Count == 0) awaitingLastFrame.TrySetResult();
                return frame;
            });
        Check.That(!release.IsCompleted && timeline.SequenceEqual(["close", "check", "frame"]),
            "Open-window unload yields to the next frame even with inline framework dispatch");
        firstFrame.SetResult();
        await awaitingLastFrame.Task.WaitAsync(TimeSpan.FromSeconds(3));
        Check.That(!release.IsCompleted, "Toolkit release remains pending while the native close is still allocated");
        lastFrame.SetResult();
        await release.WaitAsync(TimeSpan.FromSeconds(3));
        Check.That(timeline.SequenceEqual(["close", "check", "frame", "check", "frame", "check"]),
            "Native teardown completes before Toolkit cleanup and close is requested only once");

        var idleFrameRequested = false;
        await closeAndWait(() => Task.CompletedTask, () => Task.FromResult(false), () =>
        {
            idleFrameRequested = true;
            return Task.CompletedTask;
        });
        Check.That(!idleFrameRequested, "A released window does not delay unload by an extra frame");

        var repository = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "../../../.."));
        var addonRoot = Path.Combine(repository, "vendor", "KamiToolKit", "Core", "Primitives", "NativeAddon");
        var callbacks = File.ReadAllText(Path.Combine(addonRoot, "NativeAddon.VirtualTable.cs"));
        Check.That(AppearsInOrder(callbacks, "private void Finalizer(", "isFinalized = true", "OnFinalize(addon)") &&
            AppearsInOrder(callbacks, "private AtkEventListener* Destructor(", "originalVirtualTable->Dtor(addon, flags)",
                "WindowNode = null;", "RootNode = null", "InternalAddon = null;"),
            "Finalize guards stale titles before node cleanup and Dtor clears the released window and root references");
        var closing = File.ReadAllText(Path.Combine(addonRoot, "NativeAddon.Functions.cs"));
        Check.That(AppearsInOrder(closing, "public Task CloseAsync(", "CloseAndWaitForReleaseAsync(", "framework.Run(Close)",
            "framework.Run(", "IsAllocated", "framework.DelayTicks(1)"),
            "Production CloseAsync wires frame-dispatched close and release checks to the tested wait loop");

        var plugin = File.ReadAllText(Path.Combine(repository, "UndercutKing", "Plugin.cs"));
        var shutdown = plugin[plugin.IndexOf("public async ValueTask DisposeAsync()", StringComparison.Ordinal)..];
        Check.That(AppearsInOrder(shutdown, "await nativeUiStartup.DisposeAsync()", "Framework.Run(", "highlighter?.Dispose()",
            "await main.DisposeAsync()", "await KamiToolKitLibrary.DisposeAsync()"),
            "Plugin unload cancels initialization, restores live highlights, and awaits window release before clearing Toolkit");
    }

    private static bool AppearsInOrder(string source, params string[] fragments)
    {
        var start = 0;
        foreach (var fragment in fragments)
        {
            var match = source.IndexOf(fragment, start, StringComparison.Ordinal);
            if (match < 0) return false;
            start = match + fragment.Length;
        }
        return true;
    }
}
