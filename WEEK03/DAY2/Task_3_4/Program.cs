// Task 3.4 Thread-safe Logger Singleton via Lazy<T> or lock; 
// hit it from 5 Threads and 5 Tasks; print the instance hash code to prove one instance. 
// ✓ Done when: every call prints the same hash code.

using System.ComponentModel;

namespace Program
{
    public sealed class Logger
    {
        private static readonly Lazy<Logger> instance = new Lazy<Logger>(() => new Logger());

        private Logger()
        {
            Console.WriteLine("Logger instance created");
        }
        public static Logger Instance => instance.Value;

        public void Log(string message)
        {
            Console.WriteLine($"{message}| HashCode: {this.GetHashCode()}");
        }
    }
    class Program
    {
        static void Main()
        {

            Console.WriteLine("Testing Singleton");
            Thread[] threads = new Thread[5];

            for (int i = 0; i < 5; i++)
            {
                int threadNum = i + 1;
                threads[i] = new Thread(() =>
                {
                    Logger logger = Logger.Instance;
                    logger.Log($"Thread: {threadNum}");
                });
                threads[i].Start();
            }

            foreach (var thread in threads)
            {
                thread.Join();
            }

            Console.WriteLine("\nTesting Tasks...\n");

            Task[] tasks = new Task[5];

            for (int i = 0; i < 5; i++)
            {
                int taskNum = i + 1;

                tasks[i] = Task.Run(() =>
                {
                    Logger logger = Logger.Instance;
                    logger.Log($"Task Number: {taskNum}");
                });

            }
            Task.WaitAll(tasks);
            Console.WriteLine("\nCompleted. All hash codes should match.");

        }
    }
}