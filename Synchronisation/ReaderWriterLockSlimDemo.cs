/// <summary>
/// Readers can share the lock. A writer needs exclusive access, so the two reads here can overlap after the write.
/// </summary>
internal static class ReaderWriterLockSlimDemo
{
    public static void Run()
    {
        using var gate = new ReaderWriterLockSlim();
        int value = 0;
        gate.EnterWriteLock();
        try { value = 42; }
        finally { gate.ExitWriteLock(); }

        RunWorkers(2, _ => Read());
        void Read()
        {
            gate.EnterReadLock();
            try { Log($"Read {value}"); }
            finally { gate.ExitReadLock(); }
        }
    }
}
