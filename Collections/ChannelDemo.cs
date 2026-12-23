using System.Threading.Channels;

/// <summary>
/// A bounded channel lets a producer and consumer exchange items asynchronously.
/// </summary>
internal static class ChannelDemo
{
    public static async Task RunAsync()
    {
        Log("Opening the channel");
        var channel = Channel.CreateBounded<int>(1);
        async Task ProduceAsync()
        {
            Log("Writing two items");
            await channel.Writer.WriteAsync(1);
            // If the first item is still buffered, the producer waits for space.
            await channel.Writer.WriteAsync(2);
            channel.Writer.Complete();
        }

        var producer = Task.Run(ProduceAsync);
        await foreach (var item in channel.Reader.ReadAllAsync())
            Log(item);
        await producer;
    }
}
