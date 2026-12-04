using UndercutKing;

internal static class NativeUiStartupRegression
{
    internal static async Task RunAsync()
    {
        var checks = 0;
        void Check(bool condition, string name)
        {
            checks++;
            if (!condition) throw new Exception(name);
        }
        var calls = 0;
        var failures = 0;
        var reason = "";
        await using (var ready = new NativeUiStartup(_ => Task.FromResult(true), _ =>
        {
            Interlocked.Increment(ref calls);
            return Task.CompletedTask;
        }, value => reason = value, _ => failures++))
        {
            ready.Start(true, default);
            ready.Start(true, default);
            await ready.Completion.WaitAsync(TimeSpan.FromSeconds(5));
            Check(calls == 1 && reason == "DailyRoutines is loaded", "Loaded DR releases initialization exactly once");
        }
        foreach (var state in new[] { "missing", "disabled", "failed" })
        {
            var clock = new TestClock();
            var initialized = false;
            await using var timeout = new NativeUiStartup(_ =>
            {
                clock.Advance(TimeSpan.FromSeconds(60));
                return Task.FromResult(false);
            }, _ => { initialized = true; return Task.CompletedTask; }, value => reason = value, _ => failures++, clock);
            timeout.Start(true, default);
            await timeout.Completion.WaitAsync(TimeSpan.FromSeconds(5));
            Check(initialized && reason == "DailyRoutines wait reached 60 seconds", $"{state} DR allows independent startup after timeout");
        }

        var entered = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var pendingStatus = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
        calls = 0;
        var delayed = new NativeUiStartup(token =>
        {
            entered.TrySetResult();
            return pendingStatus.Task.WaitAsync(token);
        }, _ => { calls++; return Task.CompletedTask; }, _ => { }, _ => failures++);
        delayed.Start(true, default);
        await entered.Task.WaitAsync(TimeSpan.FromSeconds(5));
        Check(!delayed.Completion.IsCompleted && calls == 0, "Starting the worker does not await DR or initialize native UI");
        await delayed.DisposeAsync();
        pendingStatus.TrySetResult(true);
        delayed.Start(true, default);
        Check(calls == 0 && delayed.Completion.IsCompleted, "Unloading while waiting prevents late or repeated initialization");

        var initializing = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var continueRegistration = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        calls = 0;
        var partial = new NativeUiStartup(_ => Task.FromResult(true), async token =>
        {
            initializing.TrySetResult();
            await continueRegistration.Task.WaitAsync(token);
            token.ThrowIfCancellationRequested();
            calls++;
        }, _ => { }, _ => failures++);
        partial.Start(true, default);
        await initializing.Task.WaitAsync(TimeSpan.FromSeconds(5));
        await partial.DisposeAsync();
        continueRegistration.TrySetResult();
        Check(calls == 0, "Cancellation reaches an in-flight initializer before registration");

        using var cancellation = new CancellationTokenSource();
        cancellation.Cancel();
        await using var cancelled = new NativeUiStartup(_ => throw new Exception("Must not inspect after cancellation"),
            _ => throw new Exception("Must not initialize after cancellation"), _ => { }, _ => failures++);
        cancelled.Start(true, cancellation.Token);
        await cancelled.Completion.WaitAsync(TimeSpan.FromSeconds(5));
        Check(failures == 0, "Expected startup cancellation is handled without an error or unobserved task");
        var manualCalls = 0;
        await using var manual = new NativeUiStartup(_ => throw new Exception("Manual enable must not wait for DR"),
            _ => { manualCalls++; return Task.CompletedTask; }, value => reason = value, _ => failures++);
        manual.Start(false, default);
        await manual.Completion.WaitAsync(TimeSpan.FromSeconds(5));
        Check(manualCalls == 1 && reason == "non-boot load" && failures == 0,
            "Manual enable bypasses optional DR readiness");
        var gameContext = new UnpumpedGameContext();
        var serviceRequested = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var services = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var registered = false;
        var onDefaultScheduler = false;
        await using var background = new NativeUiStartup(_ => Task.FromResult(true), async token =>
        {
            onDefaultScheduler = SynchronizationContext.Current == null && TaskScheduler.Current == TaskScheduler.Default;
            serviceRequested.TrySetResult();
            await services.Task.ConfigureAwait(false);
            token.ThrowIfCancellationRequested();
            registered = true;
        }, _ => { }, _ => failures++);
        var previousContext = SynchronizationContext.Current;
        try
        {
            SynchronizationContext.SetSynchronizationContext(gameContext);
            background.Start(false, default);
        }
        finally { SynchronizationContext.SetSynchronizationContext(previousContext); }
        await serviceRequested.Task.WaitAsync(TimeSpan.FromSeconds(5));
        Check(!background.Completion.IsCompleted && !registered,
            "Pending service resolution yields without blocking the caller's game context");
        services.SetResult();
        await background.Completion.WaitAsync(TimeSpan.FromSeconds(5));
        Check(registered && onDefaultScheduler && gameContext.Posts == 0 && failures == 0,
            "Toolkit worker escapes an unpumped game context on manual enable");

        var root = new DirectoryInfo(AppContext.BaseDirectory);
        while (root != null && !File.Exists(Path.Combine(root.FullName, "vendor", "KamiToolKit", "KamiToolKitLibrary.cs")))
            root = root.Parent;
        if (root == null) throw new Exception("Cannot locate source for native thread-boundary checks");
        var toolkit = File.ReadAllText(Path.Combine(root.FullName, "vendor", "KamiToolKit", "KamiToolKitLibrary.cs"));
        Check(toolkit.Contains("await PluginInterface.CreateAsync<Services>().ConfigureAwait(false)") &&
            !toolkit.Contains("PluginInterface.Create<Services>()"),
            "Toolkit resolves services asynchronously without the framework's synchronous Wait wrapper");
        var plugin = File.ReadAllText(Path.Combine(root.FullName, "UndercutKing", "Plugin.cs"));
        var initialization = plugin[plugin.IndexOf("private async Task InitializeNativeUiAsync", StringComparison.Ordinal)..
            plugin.IndexOf("private void Open()", StringComparison.Ordinal)];
        Check(initialization.IndexOf("KamiToolKitLibrary.InitializeAsync", StringComparison.Ordinal) <
            initialization.IndexOf("Framework.Run", StringComparison.Ordinal),
            "Whole-toolkit initialization precedes framework dispatch of native window registration");
        Console.WriteLine($"PASS: {checks} deferred native UI startup, timeout and unload scenarios");
    }

    private sealed class TestClock : TimeProvider
    {
        private long ticks;
        public override long TimestampFrequency => TimeSpan.TicksPerSecond;
        public override long GetTimestamp() => ticks;
        internal void Advance(TimeSpan elapsed) => ticks += elapsed.Ticks;
    }

    private sealed class UnpumpedGameContext : SynchronizationContext
    {
        internal int Posts;
        public override void Post(SendOrPostCallback callback, object? state) => Interlocked.Increment(ref Posts);
    }
}
