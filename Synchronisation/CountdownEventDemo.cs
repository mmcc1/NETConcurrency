/// <summary>
/// Each worker subtracts one from the countdown. The caller can proceed when the count reaches zero.
/// </summary>
internal static class CountdownEventDemo
{
    public static void Run()
    {
        using var remaining = new CountdownEvent(3);
        for (int i = 0; i < 3; i++)
            ThreadPool.QueueUserWorkItem(_ =>
            {
                Log("Signalling completion");
                remaining.Signal();
            });

        remaining.Wait();
        Log("All three workers signalled");
    }
}
