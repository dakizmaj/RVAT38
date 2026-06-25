using System.Collections.ObjectModel;
using System.Linq;
using PharmacyApp.Component1.Helpers;
using PharmacyApp.Component1.Models;

namespace PharmacyApp.Component1.ViewModels
{
    public class ChartViewModel : BaseViewModel
    {
        private ObservableCollection<StockRecord> _stockRecords;

        private int _sufficientCount;
        private int _lowCount;
        private int _criticalCount;
        private int _expiredCount;

        public int SufficientCount
        {
            get { return _sufficientCount; }
            set { _sufficientCount = value; OnPropertyChanged(); }
        }

        public int LowCount
        {
            get { return _lowCount; }
            set { _lowCount = value; OnPropertyChanged(); }
        }

        public int CriticalCount
        {
            get { return _criticalCount; }
            set { _criticalCount = value; OnPropertyChanged(); }
        }

        public int ExpiredCount
        {
            get { return _expiredCount; }
            set { _expiredCount = value; OnPropertyChanged(); }
        }

        public ChartViewModel(ObservableCollection<StockRecord> stockRecords)
        {
            _stockRecords = stockRecords;
            UpdateChart();
        }

        public void UpdateChart()
        {
            SufficientCount = _stockRecords.Count(r => r.State == StockState.Sufficient);
            LowCount = _stockRecords.Count(r => r.State == StockState.Low);
            CriticalCount = _stockRecords.Count(r => r.State == StockState.Critical);
            ExpiredCount = _stockRecords.Count(r => r.State == StockState.Expired);
        }
    }
}