/// <summary>
/// An async stream lets the consumer process each number as soon as the producer yields it.
/// </summary>
internal static class AsyncStreamDemo
{
    public static async Task RunAsync()
    {
        Log("Requesting numbers");
        static async IAsyncEnumerable<int> Numbers()
        {
            for (int i = 1; i <= 3; i++)
            {
                yield return await Task.Run(() =>
                {
                    Log($"Producing {i}");
                    return i;
                });
            }
        }

        // Each iteration can wait asynchronously for the next number.
        await foreach (var number in Numbers())
            Log(number);
    }
}
