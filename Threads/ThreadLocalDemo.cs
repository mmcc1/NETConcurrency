/// <summary>
/// Each thread gets its own value. The factory runs on that thread the first time it reads Value.
/// </summary>
internal static class ThreadLocalDemo
{
    public static void Run()
    {
        using var id = new ThreadLocal<int>(() => Environment.CurrentManagedThreadId);
        var worker = new Thread(() => Log($"Worker value {id.Value}"));
        Log($"Caller value {id.Value}");
        worker.Start();
        worker.Join();
    }
}
