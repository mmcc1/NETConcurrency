/// <summary>
/// WaitAsync limits how long the caller waits. The original delay continues after a timeout.
/// </summary>
internal static class TimeoutDemo
{
    public static async Task RunAsync()
    {
        Log("Starting a job with a short wait limit");
        var work = Task.Run(async () =>
        {
            Log("Worker started");
            await Task.Delay(50);
            Log("Worker finished");
        });
        try
        {
            await work.WaitAsync(TimeSpan.FromMilliseconds(5));
        }
        catch (TimeoutException)
        {
            Log("Stopped waiting. The task can still finish.");
        }
        // Wait for the original task to finish before leaving this example.
        await work;
    }
}
