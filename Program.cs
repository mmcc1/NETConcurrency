var demos = new (string Topic, string Name, Func<Task> Run)[]
{
    ("Threads", "Thread", Sync(ThreadDemo.Run)),
    ("Threads", "ThreadPool", Sync(ThreadPoolDemo.Run)),
    ("Threads", "ThreadLocal", Sync(ThreadLocalDemo.Run)),
    ("Threads", "AsyncLocal", AsyncLocalDemo.RunAsync),
    ("Tasks", "TaskRun", TaskRunDemo.RunAsync),
    ("Tasks", "AsyncAwait", AsyncAwaitDemo.RunAsync),
    ("Tasks", "WhenAll", WhenAllDemo.RunAsync),
    ("Tasks", "WhenAny", WhenAnyDemo.RunAsync),
    ("Tasks", "WhenEach", WhenEachDemo.RunAsync),
    ("Tasks", "Cancellation", CancellationDemo.RunAsync),
    ("Tasks", "Timeout", TimeoutDemo.RunAsync),
    ("Tasks", "TaskCompletionSource", TaskCompletionSourceDemo.RunAsync),
    ("Tasks", "ValueTask", ValueTaskDemo.RunAsync),
    ("Tasks", "AsyncStream", AsyncStreamDemo.RunAsync),
    ("Tasks", "TaskException", TaskExceptionDemo.RunAsync),
    ("Parallelism", "ParallelInvoke", ParallelInvokeDemo.RunAsync),
    ("Parallelism", "ParallelFor", ParallelForDemo.RunAsync),
    ("Parallelism", "ParallelForEach", ParallelForEachDemo.RunAsync),
    ("Parallelism", "ParallelForEachAsync", ParallelForEachAsyncDemo.RunAsync),
    ("Parallelism", "Plinq", PlinqDemo.RunAsync),
    ("Synchronisation", "Lock", Sync(LockDemo.Run)),
    ("Synchronisation", "Monitor", Sync(MonitorDemo.Run)),
    ("Synchronisation", "Interlocked", Sync(InterlockedDemo.Run)),
    ("Synchronisation", "Volatile", Sync(VolatileDemo.Run)),
    ("Synchronisation", "SemaphoreSlim", SemaphoreSlimDemo.RunAsync),
    ("Synchronisation", "ReaderWriterLockSlim", Sync(ReaderWriterLockSlimDemo.Run)),
    ("Synchronisation", "CountdownEvent", Sync(CountdownEventDemo.Run)),
    ("Synchronisation", "Barrier", Sync(BarrierDemo.Run)),
    ("Synchronisation", "SpinWait", Sync(SpinWaitDemo.Run)),
    ("Synchronisation", "SpinLock", Sync(SpinLockDemo.Run)),
    ("Synchronisation", "Mutex", Sync(MutexDemo.Run)),
    ("Synchronisation", "Semaphore", Sync(SemaphoreDemo.Run)),
    ("Synchronisation", "AutoResetEvent", Sync(AutoResetEventDemo.Run)),
    ("Synchronisation", "ManualResetEvent", Sync(ManualResetEventDemo.Run)),
    ("Synchronisation", "ManualResetEventSlim", Sync(ManualResetEventSlimDemo.Run)),
    ("Collections", "ConcurrentDictionary", Sync(ConcurrentDictionaryDemo.Run)),
    ("Collections", "BlockingCollection", Sync(BlockingCollectionDemo.Run)),
    ("Collections", "Channel", ChannelDemo.RunAsync),
    ("Collections", "Lazy", Sync(LazyDemo.Run)),
    ("Collections", "ConcurrentQueue", Sync(ConcurrentQueueDemo.Run)),
    ("Collections", "ConcurrentStack", Sync(ConcurrentStackDemo.Run)),
    ("Collections", "ConcurrentBag", Sync(ConcurrentBagDemo.Run)),
    ("Timers", "PeriodicTimer", PeriodicTimerDemo.RunAsync),
    ("Timers", "ThreadingTimer", ThreadingTimerDemo.RunAsync),
};

if (args is ["--list"])
{
    foreach (var group in demos.GroupBy(d => d.Topic))
        Console.WriteLine($"{group.Key}: {string.Join(", ", group.Select(d => d.Name))}");
    return 0;
}

var selected = demos.Where(d => args.Length == 0 ||
    (args.Length == 1 && d.Name.Equals(args[0], StringComparison.OrdinalIgnoreCase)));

if (!selected.Any())
{
    Console.Error.WriteLine("Choose one example from dotnet run -- --list");
    return 1;
}

// Run examples one at a time so output from different demos stays separate.
foreach (var demo in selected)
{
    Console.WriteLine($"\n--- {demo.Topic} / {demo.Name} ---");
    // Keep each demo on the console main thread at entry, separate from pool workers.
    demo.Run().GetAwaiter().GetResult();
}
return 0;

// Wrap synchronous examples so the runner can handle every entry the same way.
static Func<Task> Sync(Action run) => () =>
{
    run();
    return Task.CompletedTask;
};
