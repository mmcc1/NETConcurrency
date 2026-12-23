/// <summary>
/// A failed task stores its exception. Await throws it again where the caller can catch it.
/// </summary>
internal static class TaskExceptionDemo
{
    public static async Task RunAsync()
    {
        Log("Starting a job that throws");
        var work = Task.Run(() =>
        {
            Log("Throwing inside the worker");
            throw new InvalidOperationException("Example failure");
        });
        try
        {
            await work;
        }
        catch (InvalidOperationException error)
        {
            Log($"Caught: {error.Message}");
        }
    }
}
