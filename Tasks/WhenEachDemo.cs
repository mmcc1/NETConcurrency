/// <summary>
/// WhenEach lets you process completed tasks one at a time. Either job can appear first.
/// </summary>
internal static class WhenEachDemo
{
    public static async Task RunAsync()
    {
        Log("Submitting two jobs");
        static string Work(string name)
        {
            Log($"Running {name}");
            return name;
        }

        var jobs = new[] { Task.Run(() => Work("A")), Task.Run(() => Work("B")) };
        // The loop gives us a completed task. Awaiting that task extracts its result.
        await foreach (var job in Task.WhenEach(jobs))
            Log($"Finished {await job}");
    }
}
