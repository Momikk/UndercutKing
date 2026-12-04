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
        Console.WriteLine($"PASS: {checks} deferred native UI startup, timeout and unload scenarios");
    }

    private sealed class TestClock : TimeProvider
    {
        private long ticks;
        public override long TimestampFrequency => TimeSpan.TicksPerSecond;
        public override long GetTimestamp() => ticks;
        internal void Advance(TimeSpan elapsed) => ticks += elapsed.Ticks;
    }
}
