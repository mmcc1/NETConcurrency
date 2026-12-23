using System.Collections.Concurrent;

/// <summary>
/// The stack removes the newest item first. Workers may print in a different order after removal.
/// </summary>
internal static class ConcurrentStackDemo
{
    public static void Run()
    {
        var items = new ConcurrentStack<int>();
        items.Push(1);
        items.Push(2);
        RunWorkers(2, _ => Consume());

        void Consume()
        {
            if (items.TryPop(out var item))
                Log($"Removed {item}");
        }
    }
}
