/// <summary>
/// Two jobs can hold permits at once. WaitAsync lets another job wait without blocking a thread.
/// </summary>
internal static class SemaphoreSlimDemo
{
    public static async Task RunAsync()
    {
        Log("Starting three jobs with two permits");
        using var slots = new SemaphoreSlim(2);
        async Task WorkAsync(int id)
        {
            await slots.WaitAsync();
            try
            {
                Log($"Starting {id}");
                await Task.Delay(20);
                Log($"Finished {id}");
            }
            finally
            {
                // Return the permit even if the job fails, so a waiting job can start.
                slots.Release();
            }
        }

        await Task.WhenAll(Task.Run(() => WorkAsync(1)), Task.Run(() => WorkAsync(2)), Task.Run(() => WorkAsync(3)));
    }
}
