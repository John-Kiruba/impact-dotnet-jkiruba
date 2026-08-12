using System;

namespace StockTickerConsoleApp.EventObserver
{
    public class StockTicker
    {
        private decimal price;

        public string StockName { get; }

        public StockTicker(string stockName)
        {
            StockName = stockName;
        }

        public event EventHandler<StockChangedEventArgs> PriceChanged;

        public decimal Price
        {
            get => price;
            set
            {
                if (price != value)
                {
                    price = value;
                    PriceChanged?.Invoke(this,
                        new StockChangedEventArgs(StockName, price));
                }
            }
        }
    }
}