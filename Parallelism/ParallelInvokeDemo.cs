/// <summary>
/// Invoke can run independent actions at the same time and returns once both finish.
/// </summary>
internal static class ParallelInvokeDemo
{
    public static async Task RunAsync()
    {
        Log("Submitting two independent actions");
        await Task.Run(() => Parallel.Invoke(
            () => Log("Action A"),
            () => Log("Action B")));
    }
}
