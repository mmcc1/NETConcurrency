/// <summary>
/// A ValueTask can carry an immediate result without allocating a Task. Usually you should await it only once.
/// </summary>
internal static class ValueTaskDemo
{
    public static async Task RunAsync()
    {
        static ValueTask<int> ReadAsync(int? cached)
        {
            if (cached is int value)
                return ValueTask.FromResult(value);

            return new ValueTask<int>(Task.Run(() =>
            {
                Log("Calculating a missing value");
                return 6 * 7;
            }));
        }

        Log($"Cache hit: {await ReadAsync(42)}");
        Log($"Cache miss: {await ReadAsync(null)}");
    }
}
