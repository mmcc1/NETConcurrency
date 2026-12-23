/// <summary>
/// The loop allows up to two operations in progress, including jobs waiting on the delay.
/// </summary>
internal static class ParallelForEachAsyncDemo
{
    public static async Task RunAsync()
    {
        Log("Scheduling three jobs");
        // The third job can start as soon as either of the first two finishes.
        var options = new ParallelOptions { MaxDegreeOfParallelism = 2 };
        await Parallel.ForEachAsync(new[] { 1, 2, 3 }, options, async (id, token) =>
        {
            await Task.Delay(10, token);
            Log($"Finished job {id}");
        });
    }
}
