/// <summary>
/// Increment reads, adds and writes as one atomic operation, so simultaneous increments cannot overwrite each other.
/// </summary>
internal static class InterlockedDemo
{
    public static void Run()
    {
        int count = 0;
        RunWorkers(2, id =>
        {
            Log($"Worker {id} adding 500");
            for (int i = 0; i < 500; i++)
            {
                Interlocked.Increment(ref count);
            }
        });
        Log($"Count = {count}");
    }
}
