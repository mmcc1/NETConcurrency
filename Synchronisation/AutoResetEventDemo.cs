/// <summary>
/// Each signal lets one waiter through. The first successful wait automatically closes the gate.
/// </summary>
internal static class AutoResetEventDemo
{
    public static void Run()
    {
        using var gate = new AutoResetEvent(false);
        var worker = new Thread(() =>
        {
            Log("Opening the gate");
            gate.Set();
        });
        worker.Start();
        gate.WaitOne();
        worker.Join();
        // A zero timeout checks the gate without blocking. Expect False.
        Log($"Still signalled after one wait? {gate.WaitOne(0)}");
    }
}
