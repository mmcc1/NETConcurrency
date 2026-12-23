/// <summary>
/// The first access to Value runs the factory. Both callers share its result, so initialization prints once.
/// </summary>
internal static class LazyDemo
{
    public static void Run()
    {
        var data = new Lazy<int>(() =>
        {
            Log("Initializing once");
            return 42;
        });
        RunWorkers(2, _ => Log(data.Value));
    }
}
