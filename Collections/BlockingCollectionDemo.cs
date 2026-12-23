using System.Collections.Concurrent;

/// <summary>
/// The collection holds one item. Adding a second blocks the producer until the consumer frees space.
/// </summary>
internal static class BlockingCollectionDemo
{
    public static void Run()
    {
        Log("Starting the producer");
        using var items = new BlockingCollection<int>(boundedCapacity: 1);
        var producer = new Thread(() =>
        {
            Log("Adding two items");
            items.Add(1);
            items.Add(2);
            // End the consumer loop once all remaining items have been taken.
            items.CompleteAdding();
        });
        producer.Start();
        foreach (var item in items.GetConsumingEnumerable())
            Log(item);
        producer.Join();
    }
}
