/// <summary>
/// Cancellation is cooperative. The delay observes the token and completes in the cancelled state.
/// </summary>
internal static class CancellationDemo
{
    public static async Task RunAsync()
    {
        using var stop = new CancellationTokenSource();
        Log("Registering a cancellable delay");
        var work = Task.Delay(Timeout.Infinite, stop.Token);
        // The delay has no deadline, so this request is what ends it.
        await Task.Run(() =>
        {
            Log("Requesting cancellation");
            stop.Cancel();
        });
        try
        {
            await work;
        }
        catch (OperationCanceledException) when (stop.IsCancellationRequested)
        {
            Log("Work cancelled");
        }
    }
}
