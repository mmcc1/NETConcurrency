/// <summary>
/// A mutex grants exclusive access to one thread. That same thread must release it.
/// </summary>
internal static class MutexDemo
{
    public static void Run()
    {
        using var gate = new Mutex();
        RunWorkers(4, id =>
        {
            gate.WaitOne();
            try
            {
                Log($"Worker {id} entered");
                Thread.Sleep(20); // Simulate work while holding the resource.
                Log($"Worker {id} leaving");
            }
            // Release ownership even if the protected work throws.
            finally { gate.ReleaseMutex(); }
        });
    }
}
