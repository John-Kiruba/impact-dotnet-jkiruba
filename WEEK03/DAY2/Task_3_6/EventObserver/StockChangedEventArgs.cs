using System;

namespace StockTickerConsoleApp.EventObserver
{
    public class StockChangedEventArgs : EventArgs
    {
        public string StockName { get; }
        public decimal Price { get; }

        public StockChangedEventArgs(string stockName, decimal price)
        {
            StockName = stockName;
            Price = price;
        }
    }
}