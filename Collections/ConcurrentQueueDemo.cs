using System.Collections.Concurrent;

/// <summary>
/// The queue removes the oldest item first. Workers may print in a different order after removal.
/// </summary>
internal static class ConcurrentQueueDemo
{
    public static void Run()
    {
        var items = new ConcurrentQueue<int>();
        items.Enqueue(1);
        items.Enqueue(2);
        RunWorkers(2, _ => Consume());

        void Consume()
        {
            if (items.TryDequeue(out var item))
                Log($"Removed {item}");
        }
    }
}
