/// <summary>
/// The worker publishes a result by setting a flag. The reader checks the flag before using the result.
/// </summary>
internal static class VolatileDemo
{
    public static void Run()
    {
        bool ready = false;
        int result = 0;
        var worker = new Thread(() =>
        {
            Log("Writing the result");
            result = 42;
            // Publish only after writing the result so a reader that sees true can also see 42.
            Volatile.Write(ref ready, true);
        });
        worker.Start();
        while (!Volatile.Read(ref ready))
            Thread.Yield();
        Log($"Published result = {result}");
        worker.Join();
    }
}
