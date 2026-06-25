using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows.Input;
using Microsoft.Win32;
using PharmacyApp.Component2.Helpers;
using PharmacyApp.Component2.Models;
using PharmacyApp.Component2.Services;

namespace PharmacyApp.Component2.ViewModels
{
    public class MainViewModel : BaseViewModel
    {
        private readonly PharmacyClientService _clientService;
        private readonly CsvExportService _csvExportService;

        // Recnik: kljuc je MedicationId-Month, vrednost je lista zapisa
        private Dictionary<string, List<StockRecord>> _stockRecordMap;

        private ObservableCollection<Medication> _medications;
        private ObservableCollection<string> _displayItems;
        private Medication _selectedMedication;
        private int _selectedMonth;
        private string _selectedStatistic;
        private string _statisticResult;
        private string _statusMessage;
        private bool _isConnected;

        public ObservableCollection<Medication> Medications
        {
            get { return _medications; }
            set { _medications = value; OnPropertyChanged(); }
        }

        public ObservableCollection<string> DisplayItems
        {
            get { return _displayItems; }
            set { _displayItems = value; OnPropertyChanged(); }
        }

        public Medication SelectedMedication
        {
            get { return _selectedMedication; }
            set { _selectedMedication = value; OnPropertyChanged(); }
        }

        public int SelectedMonth
        {
            get { return _selectedMonth; }
            set { _selectedMonth = value; OnPropertyChanged(); }
        }

        public string SelectedStatistic
        {
            get { return _selectedStatistic; }
            set { _selectedStatistic = value; OnPropertyChanged(); }
        }

        public string StatisticResult
        {
            get { return _statisticResult; }
            set { _statisticResult = value; OnPropertyChanged(); }
        }

        public string StatusMessage
        {
            get { return _statusMessage; }
            set { _statusMessage = value; OnPropertyChanged(); }
        }

        public bool IsConnected
        {
            get { return _isConnected; }
            set { _isConnected = value; OnPropertyChanged(); }
        }

        public List<int> Months { get; } = new List<int> { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12 };

        public List<string> StatisticMethods { get; } = new List<string>
        {
            "Prosečna cena po kategoriji",
            "Medijalna količina po kategoriji",
            "Broj artikala u kritičnom stanju"
        };

        public ICommand LoadDataCommand { get; }
        public ICommand FetchRecordsCommand { get; }
        public ICommand CalculateStatisticCommand { get; }
        public ICommand ExportToCsvCommand { get; }

        public MainViewModel()
        {
            _clientService = new PharmacyClientService();
            _csvExportService = new CsvExportService();
            _stockRecordMap = new Dictionary<string, List<StockRecord>>();
            DisplayItems = new ObservableCollection<string>();
            Medications = new ObservableCollection<Medication>();
            SelectedMonth = DateTime.Now.Month;

            LoadDataCommand = new RelayCommand(LoadData);
            FetchRecordsCommand = new RelayCommand(FetchRecords, CanFetchRecords);
            CalculateStatisticCommand = new RelayCommand(CalculateStatistic, CanCalculateStatistic);
            ExportToCsvCommand = new RelayCommand(ExportToCsv, CanExport);
        }

        private void LoadData(object parameter)
        {
            try
            {
                List<Medication> medications = _clientService.GetAllMedications();
                Medications = new ObservableCollection<Medication>(medications);
                IsConnected = true;
                StatusMessage = string.Format("Učitano {0} lekova.", medications.Count);
            }
            catch (Exception ex)
            {
                IsConnected = false;
                StatusMessage = string.Format("Greška pri povezivanju: {0}", ex.Message);

                // Defaultni podaci ako nema konekcije
                Medications = new ObservableCollection<Medication>
                {
                    new Medication { Id = Guid.NewGuid(), Name = "Brufen", Category = "Analgetik" },
                    new Medication { Id = Guid.NewGuid(), Name = "Amoksicilin", Category = "Antibiotik" },
                    new Medication { Id = Guid.NewGuid(), Name = "Vitamin C", Category = "Vitamin" }
                };
            }
        }

        private bool CanFetchRecords(object parameter)
        {
            return SelectedMedication != null && SelectedMonth > 0;
        }

        private void FetchRecords(object parameter)
        {
            try
            {
                int year = DateTime.Now.Year;
                List<StockRecord> records = _clientService.GetStockRecordsByMedicationAndMonth(
                    SelectedMedication.Id, SelectedMonth, year);

                string key = string.Format("{0}-{1}", SelectedMedication.Id, SelectedMonth);

                if (_stockRecordMap.ContainsKey(key))
                    _stockRecordMap[key] = records;
                else
                    _stockRecordMap.Add(key, records);

                RefreshDisplayItems();
                StatusMessage = string.Format("Učitano {0} zapisa za lek {1}, mesec {2}.",
                    records.Count, SelectedMedication.Name, SelectedMonth);
            }
            catch (Exception ex)
            {
                StatusMessage = string.Format("Greška: {0}", ex.Message);
            }
        }

        private void RefreshDisplayItems()
        {
            DisplayItems.Clear();
            foreach (KeyValuePair<string, List<StockRecord>> entry in _stockRecordMap)
            {
                foreach (StockRecord record in entry.Value)
                {
                    string item = string.Format("({0}, {1}) -> [količina: {2}, cena: {3} RSD, stanje: {4}]",
                        record.MedicationId,
                        record.RecordedAt.ToString("dd.MM.yyyy"),
                        record.QuantityAvailable,
                        record.PricePerUnit,
                        record.State);
                    DisplayItems.Add(item);
                }
            }

            if (DisplayItems.Count == 0)
                DisplayItems.Add("Nema zapisa za izabrani lek i mesec.");
        }

        private bool CanCalculateStatistic(object parameter)
        {
            return !string.IsNullOrEmpty(SelectedStatistic) && _stockRecordMap.Count > 0;
        }

        private void CalculateStatistic(object parameter)
        {
            List<StockRecord> allRecords = _stockRecordMap.Values
                .SelectMany(r => r)
                .ToList();

            if (SelectedStatistic == "Prosečna cena po kategoriji")
            {
                // Uzimamo sve lekove i grupišemo zapise po kategoriji
                Dictionary<string, List<double>> pricesByCategory = new Dictionary<string, List<double>>();

                foreach (StockRecord record in allRecords)
                {
                    Medication med = Medications.FirstOrDefault(m => m.Id == record.MedicationId);
                    if (med == null) continue;

                    if (!pricesByCategory.ContainsKey(med.Category))
                        pricesByCategory[med.Category] = new List<double>();

                    pricesByCategory[med.Category].Add(record.PricePerUnit);
                }

                System.Text.StringBuilder sb = new System.Text.StringBuilder();
                foreach (KeyValuePair<string, List<double>> entry in pricesByCategory)
                {
                    double avg = entry.Value.Average();
                    sb.AppendLine(string.Format("{0}: {1:F2} RSD", entry.Key, avg));
                }
                StatisticResult = sb.ToString();
            }
            else if (SelectedStatistic == "Medijalna količina po kategoriji")
            {
                Dictionary<string, List<int>> quantitiesByCategory = new Dictionary<string, List<int>>();

                foreach (StockRecord record in allRecords)
                {
                    Medication med = Medications.FirstOrDefault(m => m.Id == record.MedicationId);
                    if (med == null) continue;

                    if (!quantitiesByCategory.ContainsKey(med.Category))
                        quantitiesByCategory[med.Category] = new List<int>();

                    quantitiesByCategory[med.Category].Add(record.QuantityAvailable);
                }

                System.Text.StringBuilder sb = new System.Text.StringBuilder();
                foreach (KeyValuePair<string, List<int>> entry in quantitiesByCategory)
                {
                    List<int> sorted = entry.Value.OrderBy(x => x).ToList();
                    double median;
                    int count = sorted.Count;
                    if (count % 2 == 0)
                        median = (sorted[count / 2 - 1] + sorted[count / 2]) / 2.0;
                    else
                        median = sorted[count / 2];

                    sb.AppendLine(string.Format("{0}: {1}", entry.Key, median));
                }
                StatisticResult = sb.ToString();
            }
            else if (SelectedStatistic == "Broj artikala u kritičnom stanju")
            {
                int criticalCount = allRecords.Count(r => r.State == StockState.Critical);
                StatisticResult = string.Format("Broj artikala u kritičnom stanju: {0}", criticalCount);
            }
        }

        private bool CanExport(object parameter)
        {
            return _stockRecordMap.Count > 0;
        }

        private void ExportToCsv(object parameter)
        {
            SaveFileDialog dialog = new SaveFileDialog();
            dialog.Filter = "CSV fajlovi (*.csv)|*.csv";
            dialog.FileName = "pharmacy_export.csv";

            if (dialog.ShowDialog() == true)
            {
                _csvExportService.Export(dialog.FileName, _stockRecordMap);
                StatusMessage = string.Format("Podaci exportovani u: {0}", dialog.FileName);
            }
        }
    }
}