using System;

namespace StockTickerConsoleApp.EventObserver
{
    public class Investor
    {
        public string Name { get; }

        public Investor(string name)
        {
            Name = name;
        }

        public void OnPriceChanged(object sender, StockChangedEventArgs e)
        {
            Console.WriteLine($"{Name} received update: {e.StockName} = {e.Price:C}");
        }
    }
}