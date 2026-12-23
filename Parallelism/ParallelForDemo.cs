/// <summary>
/// Parallel.For can run iterations concurrently and waits for all of them before returning.
/// </summary>
internal static class ParallelForDemo
{
    public static async Task RunAsync()
    {
        int[] squares = new int[5];
        // Each iteration writes to a different array element, so the workers need no lock.
        var work = Task.Run(() => Parallel.For(0, squares.Length, i =>
        {
            squares[i] = i * i;
            Log($"Squared {i}");
        }));
        Log($"Input: {string.Join(", ", Enumerable.Range(0, squares.Length))}");
        await work;
        Log(string.Join(", ", squares));
    }
}
