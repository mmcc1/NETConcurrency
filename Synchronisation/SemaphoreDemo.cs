/// <summary>
/// Two permits allow up to two workers inside at once. WaitOne blocks a thread when both permits are in use.
/// </summary>
internal static class SemaphoreDemo
{
    public static void Run()
    {
        using var gate = new Semaphore(2, 2);
        RunWorkers(4, id =>
        {
            gate.WaitOne();
            try
            {
                Log($"Worker {id} entered");
                Thread.Sleep(20); // Simulate work while holding the resource.
                Log($"Worker {id} leaving");
            }
            // Return the permit even if the work fails.
            finally { gate.Release(); }
        });
    }
}
