// Task 3.3 FetchUserDataAsync() with 3s Task.Delay, printing before/after await;
//  three async fetches run with Task.WhenAll(), measuring concurrent vs sequential time.
//  ✓ Done when: Task.WhenAll shows a measurable speedup over sequential awaits.


using System.Diagnostics;

namespace Program
{

    class Program
    {
        static async Task Main()
        {
            Console.WriteLine("Sequential Fetch\n\n");
            var sequentialTimer = Stopwatch.StartNew();

            var user1 = await FetchUserDataAsync("user 1");
            var user2 = await FetchUserDataAsync("user 2");
            var user3 = await FetchUserDataAsync("user 3");

            sequentialTimer.Stop();
            Console.WriteLine($"Sequential Time Elapsed:{sequentialTimer.ElapsedMilliseconds} ms\n");

            Console.WriteLine("Concurrent Execution: WhenAll()\n\n");

            var concurrentTimer = Stopwatch.StartNew();

            Task<string> task4 = FetchUserDataAsync("user 4");
            Task<string> task5 = FetchUserDataAsync("user 5");
            Task<string> task6 = FetchUserDataAsync("user 6");

            string[] taskArray = await Task.WhenAll(task4, task5, task6);

            concurrentTimer.Stop();
            foreach (var t in taskArray)
            {
                Console.WriteLine(t);
            }

            Console.WriteLine($"Concurrent Time Elapsed: {concurrentTimer.ElapsedMilliseconds} ms\n");

        }
        static async Task<string> FetchUserDataAsync(string userName)
        {
            Console.WriteLine($"{userName}: Before delay");

            await Task.Delay(3000);

            Console.WriteLine($"{userName}: After Delay");

            return $"{userName}: Data Fetched";

        }

    }
}