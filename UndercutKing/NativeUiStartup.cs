namespace UndercutKing;

// The load entry point returns before this worker waits for optional peers.
internal sealed class NativeUiStartup(
    Func<CancellationToken, Task<bool>> isDailyRoutinesLoaded,
    Func<CancellationToken, Task> initialize,
    Action<string> released,
    Action<Exception> failed,
    TimeProvider? timeProvider = null) : IAsyncDisposable
{
    internal static readonly TimeSpan MaximumWait = TimeSpan.FromSeconds(60);
    private readonly TimeProvider clock = timeProvider ?? TimeProvider.System;
    private readonly CancellationTokenSource lifetime = new();
    private readonly object gate = new();
    private Task completion = Task.CompletedTask;
    private bool started;
    private bool stopping;

    internal Task Completion { get { lock (gate) return completion; } }

    internal void Start(bool waitForDailyRoutines, CancellationToken loadCancellation)
    {
        lock (gate)
        {
            if (started || stopping) return;
            started = true;
            // Task.Run selects the default scheduler even when LoadAsync is called
            // from the game synchronization context. Task.Yield would retain it.
            completion = Task.Run(() => RunAsync(waitForDailyRoutines, loadCancellation));
        }
    }

    private async Task RunAsync(bool waitForDailyRoutines, CancellationToken loadCancellation)
    {
        using var linked = CancellationTokenSource.CreateLinkedTokenSource(lifetime.Token, loadCancellation);
        var token = linked.Token;
        try
        {
            token.ThrowIfCancellationRequested();
            if (waitForDailyRoutines)
            {
                var start = clock.GetTimestamp();
                while (true)
                {
                    var ready = await isDailyRoutinesLoaded(token).ConfigureAwait(false);
                    token.ThrowIfCancellationRequested();
                    if (ready)
                    {
                        released("DailyRoutines is loaded");
                        break;
                    }
                    var remaining = MaximumWait - clock.GetElapsedTime(start);
                    if (remaining <= TimeSpan.Zero)
                    {
                        released("DailyRoutines wait reached 60 seconds");
                        break;
                    }
                    await Task.Delay(remaining < TimeSpan.FromMilliseconds(250)
                        ? remaining : TimeSpan.FromMilliseconds(250), clock, token).ConfigureAwait(false);
                }
            }
            else
            {
                released("non-boot load");
            }
            token.ThrowIfCancellationRequested();
            await initialize(token).ConfigureAwait(false);
        }
        catch (OperationCanceledException) when (token.IsCancellationRequested) { }
        catch (Exception ex) { failed(ex); }
    }

    public async ValueTask DisposeAsync()
    {
        Task pending;
        lock (gate)
        {
            if (!stopping)
            {
                stopping = true;
                lifetime.Cancel();
            }
            pending = completion;
        }
        await pending;
        lifetime.Dispose();
    }
}
