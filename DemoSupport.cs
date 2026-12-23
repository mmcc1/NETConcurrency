global using static DemoSupport;

internal static class DemoSupport
{
    public static void Log(object message) =>
        Console.WriteLine($"[thread {Environment.CurrentManagedThreadId}] {message}");

    // Dedicated threads keep even very short jobs on distinct workers.
    public static void RunWorkers(int count, Action<int> work)
    {
        using var start = new ManualResetEventSlim();
        var workers = new Thread[count];
        for (int i = 0; i < count; i++)
        {
            int id = i + 1;
            workers[i] = new Thread(() =>
            {
                start.Wait();
                work(id);
            });
            workers[i].Start();
        }

        start.Set();
        foreach (var worker in workers)
            worker.Join();
    }
}
