/// <summary>
/// The worker changes the shared condition and signals a waiter while holding the same lock.
/// </summary>
internal static class MonitorDemo
{
    public static void Run()
    {
        var gate = new object();
        bool ready = false;
        var worker = new Thread(() =>
        {
            lock (gate)
            {
                Log("Signalling readiness");
                ready = true;
                Monitor.Pulse(gate);
            }
        });
        worker.Start();
        lock (gate)
        {
            // Check the condition under the lock in case the worker signalled before we started waiting.
            while (!ready)
                Monitor.Wait(gate); // Releases the lock until signalled, then reacquires it.
        }
        worker.Join();
        Log("Worker ready");
    }
}
