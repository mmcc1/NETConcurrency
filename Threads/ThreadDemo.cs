/// <summary>
/// A dedicated thread runs the delegate once. Start lets the caller and worker proceed independently.
/// </summary>
internal static class ThreadDemo
{
    public static void Run()
    {
        Log("Starting a dedicated thread");
        var worker = new Thread(() => Log("Hello from a dedicated thread"));
        worker.Start();
        worker.Join(); // Wait for the worker to finish.
    }
}
