/// <summary>
/// The value follows the logical operation. Task.Run inherits it even when the worker uses a different thread.
/// </summary>
internal static class AsyncLocalDemo
{
    public static async Task RunAsync()
    {
        Log("Setting the request context");
        var request = new AsyncLocal<string>();
        request.Value = "Order 42";
        await Task.Run(() => Log($"Inherited context: {request.Value}"));
    }
}
