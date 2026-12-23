/// <summary>
/// Set opens the gate for all waiters and it stays open until someone calls Reset.
/// </summary>
internal static class ManualResetEventDemo
{
    public static void Run()
    {
        using var gate = new ManualResetEvent(false);
        var worker = new Thread(() =>
        {
            Log("Opening the gate");
            gate.Set();
        });
        worker.Start();
        gate.WaitOne();
        worker.Join();
        // A zero timeout checks the gate without blocking. Expect True.
        Log($"Still signalled after one wait? {gate.WaitOne(0)}");
    }
}
