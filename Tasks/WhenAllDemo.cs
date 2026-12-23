/// <summary>
/// WhenAll waits for both calculations. The results follow the input order even if the second task finishes first.
/// </summary>
internal static class WhenAllDemo
{
    public static async Task RunAsync()
    {
        Log("Submitting two calculations");
        static int Add(int a, int b)
        {
            Log($"Adding {a} and {b}");
            return a + b;
        }

        var first = Task.Run(() => Add(2, 3));
        var second = Task.Run(() => Add(4, 5));
        var results = await Task.WhenAll(first, second);
        Log(string.Join(", ", results));
    }
}
