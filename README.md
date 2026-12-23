# C# concurrency examples

Use the .NET 11 SDK. No extra packages are required.

- `dotnet run` runs all examples.
- `dotnet run -- --list` lists names by topic.
- `dotnet run -- WhenAll` runs one example.
 
This demo app captures the main features of concurrency in C#: 
 
-Collections
-Parallelism
-Synchronisation
-Tasks
-Threads
-Timers

Start with Threads/ThreadDemo.cs, Tasks/AsyncAwaitDemo.cs and Tasks/WhenAllDemo.cs.
Compare Synchronisation/LockDemo.cs with InterlockedDemo.cs for two ways to protect a counter.
Compare Collections/BlockingCollectionDemo.cs with ChannelDemo.cs for blocking and async consumers.

## Reading the output

Every demo prints at least two managed thread IDs. Try `dotnet run -- Mutex` and
compare it with `dotnet run -- Semaphore`. Four workers compete in both examples.
The mutex admits one at a time. The semaphore allows up to two.

`DemoSupport.cs` contains the thread ID logger and a helper that starts dedicated
workers together and joins them before returning. The console runner starts each
demo on the main thread so pool callbacks always run on a different thread.

In the async and parallel examples the two threads can be the caller and one
pool worker. The pool may reuse that worker for several jobs. Multiple thread IDs
show participation, not necessarily simultaneous execution on separate cores.
Some examples use Task.Run to make that handoff visible. Awaiting a delay or
timer normally needs no extra worker.
The short delays simulate work. Spin waiting can consume CPU and is intended for very short waits.

The examples cover common built-in concurrency APIs. Each feature has its own class.
To add an example, register its Run or RunAsync method in Program.cs.
