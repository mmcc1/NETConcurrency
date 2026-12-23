/// <summary>
/// The timer runs a callback on the thread pool. The completion source lets us await that callback.
/// </summary>
internal static class ThreadingTimerDemo
{
    public static async Task RunAsync()
    {
        Log("Scheduling a callback");
        var fired = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        // An infinite repeat period makes this a one-shot timer. Async disposal waits for callbacks to finish.
        await using var timer = new System.Threading.Timer(_ =>
        {
            Log("Running the callback");
            fired.SetResult();
        }, null, 20, Timeout.Infinite);
        await fired.Task;
        Log("One-shot timer fired");
    }
}
