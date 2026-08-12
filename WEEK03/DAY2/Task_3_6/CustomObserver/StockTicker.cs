using System.Collections.Generic;

namespace StockTickerConsoleApp.CustomObserver
{
    public class StockTicker
    {
        private readonly List<IObserver> observers = new List<IObserver>();

        private decimal price;

        public string StockName { get; }

        public StockTicker(string stockName)
        {
            StockName = stockName;
        }

        public void Attach(IObserver observer)
        {
            observers.Add(observer);
        }

        public void Detach(IObserver observer)
        {
            observers.Remove(observer);
        }

        public decimal Price
        {
            get => price;
            set
            {
                if (price != value)
                {
                    price = value;
                    NotifyObservers();
                }
            }
        }

        private void NotifyObservers()
        {
            foreach (var observer in observers)
            {
                observer.Update(StockName, price);
            }
        }
    }
}