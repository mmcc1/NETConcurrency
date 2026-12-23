/// <summary>
/// Both participants must finish phase one before either can start phase two.
/// </summary>
internal static class BarrierDemo
{
    public static void Run()
    {
        using var barrier = new Barrier(2);
        void Work()
        {
            Log("Phase one complete");
            // Report arrival and wait for the other participant to arrive.
            barrier.SignalAndWait();
            Log("Starting phase two");
        }

        var worker = new Thread(Work);
        worker.Start();
        Work();
        worker.Join();
    }
}
