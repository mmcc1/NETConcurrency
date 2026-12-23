/// <summary>
/// An incomplete await lets the caller continue while the delay runs. No thread has to sleep for 20 ms.
/// </summary>
internal static class AsyncAwaitDemo
{
    public static async Task RunAsync()
    {
        Log("Waiting without blocking the thread");
        await Task.Run(async () =>
        {
            Log("Worker starting the delay");
            await Task.Delay(20);
        });
        Log("Resumed");
    }
}
