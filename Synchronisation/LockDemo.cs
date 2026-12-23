/// <summary>
/// Only one worker at a time can hold the same lock. This protects the entire read, increment and write sequence.
/// </summary>
internal static class LockDemo
{
    public static void Run()
    {
        var gate = new Lock();
        int count = 0;
        RunWorkers(2, id =>
        {
            Log($"Worker {id} adding 500");
            for (int i = 0; i < 500; i++)
            {
                lock (gate)
                {
                    count++;
                }
            }
        });
        Log($"Count = {count}");
    }
}
