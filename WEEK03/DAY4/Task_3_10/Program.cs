using System.Diagnostics;

const int OperationCount = 100;
const int OperationDelayMs = 100;

void SimulatedWork()
{
    Thread.Sleep(OperationDelayMs);
}

Console.WriteLine($"Running {OperationCount} simulated {OperationDelayMs}ms operations");
Console.WriteLine("using sequential foreach, raw Thread, Task.Run, and Parallel.ForEach.\n");

var results = new List<(string Label, long Ms)>();
var sw = Stopwatch.StartNew();

// 1. Sequential foreach (baseline) — everything happens one after another.
sw.Restart();
for (int i = 0; i < OperationCount; i++)
{
    SimulatedWork();
}
sw.Stop();
results.Add(("Sequential foreach", sw.ElapsedMilliseconds));

// 2. One raw Thread per operation.
sw.Restart();
var threads = new Thread[OperationCount];
for (int i = 0; i < OperationCount; i++)
{
    threads[i] = new Thread(SimulatedWork);
    threads[i].Start();
}
foreach (var t in threads) t.Join();
sw.Stop();
results.Add(("Thread (one per op)", sw.ElapsedMilliseconds));

// 3. Task.Run for each operation, using the thread pool.
sw.Restart();
var tasks = new Task[OperationCount];
for (int i = 0; i < OperationCount; i++)
{
    tasks[i] = Task.Run(SimulatedWork);
}
Task.WaitAll(tasks);
sw.Stop();
results.Add(("Task.Run", sw.ElapsedMilliseconds));

// 4. Parallel.ForEach, which partitions work across the thread pool.
sw.Restart();
Parallel.ForEach(Enumerable.Range(0, OperationCount), _ => SimulatedWork());
sw.Stop();
results.Add(("Parallel.ForEach", sw.ElapsedMilliseconds));

Console.WriteLine("Results:");
foreach (var (label, ms) in results)
{
    Console.WriteLine($"  {label,-22}: {ms,6} ms");
}

var sequential = results.First(r => r.Label == "Sequential foreach").Ms;
var parallelForEach = results.First(r => r.Label == "Parallel.ForEach").Ms;

Console.WriteLine();
Console.WriteLine(parallelForEach < sequential
    ? $"Parallel.ForEach ({parallelForEach} ms) was faster than sequential foreach ({sequential} ms), as expected."
    : $"Unexpected: Parallel.ForEach ({parallelForEach} ms) was not faster than sequential foreach ({sequential} ms).");

Console.WriteLine("\nNotes:");
Console.WriteLine("- Sequential foreach takes ~= OperationCount * OperationDelayMs (all 100ms delays are serialized).");
Console.WriteLine("- Thread, Task.Run, and Parallel.ForEach all run the delays concurrently across CPU cores.");
Console.WriteLine("- Parallel.ForEach is typically the most efficient of the three because it reuses pooled");
Console.WriteLine("  threads and partitions work instead of creating 100 new OS threads or 100 individual tasks.");
