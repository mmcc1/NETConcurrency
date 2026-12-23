/// <summary>
/// This lighter gate can briefly spin before blocking. Like ManualResetEvent, it stays open until Reset.
/// </summary>
internal static class ManualResetEventSlimDemo
{
    public static void Run()
    {
        using var gate = new ManualResetEventSlim(false);
        var worker = new Thread(() =>
        {
            Log("Opening the gate");
            gate.Set();
        });
        worker.Start();
        gate.Wait();
        worker.Join();
        // Wait(0) checks the gate immediately. The first wait left it open.
        Log($"Still signalled after one wait? {gate.Wait(0)}");
    }
}
