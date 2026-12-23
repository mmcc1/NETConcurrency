/// <summary>
/// WhenAny returns the first task to finish. The shorter delay usually wins, but scheduling can affect the result.
/// </summary>
internal static class WhenAnyDemo
{
    public static async Task RunAsync()
    {
        Log("Starting two delays");
        static async Task WorkAsync(int milliseconds)
        {
            await Task.Delay(milliseconds);
            Log($"Finished the {milliseconds} ms delay");
        }

        var a = Task.Run(() => WorkAsync(10));
        var b = Task.Run(() => WorkAsync(30));
        var winner = await Task.WhenAny(a, b);
        Log(winner == a ? "A finished first" : "B finished first");
        // The other delay keeps running, so let it finish too.
        await Task.WhenAll(a, b);
    }
}
