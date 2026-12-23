using System.Collections.Concurrent;

/// <summary>
/// A thread-safe bag gives no ordering guarantee. Either consumer can take either item.
/// </summary>
internal static class ConcurrentBagDemo
{
    public static void Run()
    {
        var items = new ConcurrentBag<int>();
        items.Add(1);
        items.Add(2);
        RunWorkers(2, _ => Consume());

        void Consume()
        {
            if (items.TryTake(out var item))
                Log($"Removed {item}");
        }
    }
}
