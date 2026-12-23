using System.Collections.Concurrent;

/// <summary>
/// AddOrUpdate safely combines concurrent updates to the same key.
/// </summary>
internal static class ConcurrentDictionaryDemo
{
    public static void Run()
    {
        var counts = new ConcurrentDictionary<string, int>();
        RunWorkers(2, id =>
        {
            Log($"Worker {id} counting cat");
            // The update function can be retried, so keep it free of side effects.
            counts.AddOrUpdate("cat", 1, (_, old) => old + 1);
        });
        Log($"cat appeared {counts["cat"]} times");
    }
}
