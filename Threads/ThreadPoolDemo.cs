/// <summary>
/// The thread pool chooses a worker for the callback and can reuse it for later jobs.
/// </summary>
internal static class ThreadPoolDemo
{
    public static void Run()
    {
        Log("Queuing a callback");
        using var done = new ManualResetEventSlim();
        ThreadPool.QueueUserWorkItem(_ =>
        {
            Log($"Pool thread {Environment.CurrentManagedThreadId}");
            done.Set();
        });
        // The caller blocks until Set. If the worker already signalled, Wait returns immediately.
        done.Wait();
    }
}
