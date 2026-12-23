/// <summary>
/// A waiting thread can spend CPU time spinning. Keep the protected work very short.
/// </summary>
internal static class SpinLockDemo
{
    public static void Run()
    {
        var gate = new SpinLock();
        int count = 0;
        RunWorkers(2, id =>
        {
            Log($"Worker {id} adding 50");
            for (int i = 0; i < 50; i++)
            {
                // Each worker tracks whether it acquired the lock so it only releases a lock it owns.
                bool taken = false;
                try
                {
                    gate.Enter(ref taken);
                    count++;
                }
                finally
                {
                    if (taken) gate.Exit();
                }
            }
        });
        Log($"Count = {count}");
    }
}
