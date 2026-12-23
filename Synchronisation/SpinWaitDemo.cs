/// <summary>
/// SpinUntil repeatedly checks a condition and may yield to other threads. Use it for very short waits.
/// </summary>
internal static class SpinWaitDemo
{
    public static void Run()
    {
        bool done = false;
        var worker = new Thread(() =>
        {
            Log("Publishing completion");
            Volatile.Write(ref done, true);
        });
        worker.Start();
        SpinWait.SpinUntil(() => Volatile.Read(ref done));
        worker.Join();
        Log("Worker signalled");
    }
}
