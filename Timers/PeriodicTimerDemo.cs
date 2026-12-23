/// <summary>
/// Each asynchronous wait resumes on a tick. The loop stops after three ticks and disposes the timer.
/// </summary>
internal static class PeriodicTimerDemo
{
    public static async Task RunAsync()
    {
        Log("Starting the timer");
        using var timer = new PeriodicTimer(TimeSpan.FromMilliseconds(20));
        await Task.Run(async () =>
        {
            for (int i = 1; i <= 3; i++)
                if (await timer.WaitForNextTickAsync())
                    Log($"Tick {i}");
        });
    }
}
