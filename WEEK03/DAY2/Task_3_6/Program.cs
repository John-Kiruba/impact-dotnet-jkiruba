using System;
using Custom = StockTickerConsoleApp.CustomObserver;
using Events = StockTickerConsoleApp.EventObserver;

namespace StockTickerConsoleApp
{
    class Program
    {
        static void Main(string[] args)
        {
            RunCustomObserver();

            Console.WriteLine("\n----------------------------\n");

            RunEventObserver();

            Console.ReadKey();
        }

        static void RunCustomObserver()
        {
            Console.WriteLine("CUSTOM OBSERVER IMPLEMENTATION");

            var stock = new Custom.StockTicker("ABC Ltd");

            var alice = new Custom.Investor("Alice");
            var bob = new Custom.Investor("Bob");

            stock.Attach(alice);
            stock.Attach(bob);

            stock.Price = 100m;
            stock.Price = 110m;
        }

        static void RunEventObserver()
        {
            Console.WriteLine("EVENT IMPLEMENTATION");

            var stock = new Events.StockTicker("XYZ Ltd");

            var alice = new Events.Investor("Alice");
            var bob = new Events.Investor("Bob");

            stock.PriceChanged += alice.OnPriceChanged;
            stock.PriceChanged += bob.OnPriceChanged;

            stock.Price = 250m;
            stock.Price = 275m;
        }
    }
}