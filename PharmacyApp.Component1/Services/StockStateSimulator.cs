using System;
using System.Collections.ObjectModel;
using System.Windows.Threading;
using PharmacyApp.Component1.Models;

namespace PharmacyApp.Component1.Services
{
    public class StockStateSimulator
    {
        private readonly DispatcherTimer _timer;
        private readonly ObservableCollection<StockRecord> _stockRecords;
        private readonly Action _onStateChanged;

        public StockStateSimulator(ObservableCollection<StockRecord> stockRecords, Action onStateChanged)
        {
            _stockRecords = stockRecords;
            _onStateChanged = onStateChanged;

            _timer = new DispatcherTimer();
            _timer.Interval = TimeSpan.FromSeconds(5);
            _timer.Tick += OnTick;
        }

        public void Start()
        {
            _timer.Start();
        }

        public void Stop()
        {
            _timer.Stop();
        }

        private void OnTick(object sender, EventArgs e)
        {
            foreach (StockRecord record in _stockRecords)
            {
                record.State = GetNextState(record.State);
            }
            _onStateChanged?.Invoke();
        }

        private StockState GetNextState(StockState current)
        {
            switch (current)
            {
                case StockState.Sufficient: return StockState.Low;
                case StockState.Low: return StockState.Critical;
                case StockState.Critical: return StockState.Expired;
                case StockState.Expired: return StockState.Sufficient;
                default: return StockState.Sufficient;
            }
        }
    }
}