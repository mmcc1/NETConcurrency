/// <summary>
/// A completion source turns a callback into a task that other code can await.
/// </summary>
internal static class TaskCompletionSourceDemo
{
    public static async Task RunAsync()
    {
        Log("Preparing to receive a callback");
        // Queue any waiting continuations so SetResult does not run them inside the callback.
        var reply = new TaskCompletionSource<string>(TaskCreationOptions.RunContinuationsAsynchronously);
        ThreadPool.QueueUserWorkItem(_ =>
        {
            Log("Running the callback");
            reply.SetResult("Callback completed");
        });
        Log(await reply.Task);
    }
}
