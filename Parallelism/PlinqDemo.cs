/// <summary>
/// AsParallel lets LINQ split the query across workers. AsOrdered preserves the original order of the even numbers.
/// </summary>
internal static class PlinqDemo
{
    public static async Task RunAsync()
    {
        var numbers = Enumerable.Range(1, 10).ToArray();
        Log($"Input: {string.Join(", ", numbers)}");
        var even = await Task.Run(() => numbers.AsParallel().AsOrdered().Where(n =>
        {
            Log($"Testing {n}");
            return n % 2 == 0;
        }).ToArray());
        Log(string.Join(", ", even));
    }
}
