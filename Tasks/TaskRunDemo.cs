/// <summary>
/// Task.Run queues the calculation on the thread pool. Await retrieves the sum when the work finishes.
/// </summary>
internal static class TaskRunDemo
{
    public static async Task RunAsync()
    {
        Log("Submitting a calculation");
        var sum = await Task.Run(() =>
        {
            Log("Calculating the sum");
            return Enumerable.Range(1, 100).Sum();
        });
        Log($"Sum = {sum}");
    }
}
