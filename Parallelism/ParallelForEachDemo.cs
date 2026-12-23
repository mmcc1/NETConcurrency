/// <summary>
/// Parallel.ForEach distributes items among workers. The colours may print in any order.
/// </summary>
internal static class ParallelForEachDemo
{
    public static async Task RunAsync()
    {
        var colours = new[] { "red", "green", "blue" };
        Log($"Submitting {colours.Length} colours");
        await Task.Run(() => Parallel.ForEach(colours, colour => Log(colour)));
    }
}
