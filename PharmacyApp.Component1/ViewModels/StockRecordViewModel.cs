using System;
using System.Collections.ObjectModel;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Input;
using PharmacyApp.Component1.Helpers;
using PharmacyApp.Component1.Interfaces;
using PharmacyApp.Component1.Models;
using PharmacyApp.Component1.Services;

namespace PharmacyApp.Component1.ViewModels
{
    public class StockRecordViewModel : BaseViewModel
    {
        private readonly IDataService _dataService;
        private readonly ILogService _logService;

        private ObservableCollection<StockRecord> _stockRecords;
        private StockRecord _selectedStockRecord;
        private string _searchText;

        private string _validationMessage;
        public string ValidationMessage
        {
            get { return _validationMessage; }
            set { _validationMessage = value; OnPropertyChanged(); }
        }

        private StockStateSimulator _simulator;
        private ChartViewModel _chartViewModel;

        public ChartViewModel ChartViewModel
        {
            get { return _chartViewModel; }
            set { _chartViewModel = value; OnPropertyChanged(); }
        }

        private readonly Stack<List<StockRecord>> _undoStack = new Stack<List<StockRecord>>();
        private readonly Stack<List<StockRecord>> _redoStack = new Stack<List<StockRecord>>();

        private ObservableCollection<StockRecordDisplay> _displayStockRecords;
        public ObservableCollection<StockRecordDisplay> DisplayStockRecords
        {
            get { return _displayStockRecords; }
            set { _displayStockRecords = value; OnPropertyChanged(); }
        }
        public ObservableCollection<StockRecord> StockRecords
        {
            get { return _stockRecords; }
            set { _stockRecords = value; OnPropertyChanged(); }
        }

        public StockRecord SelectedStockRecord
        {
            get { return _selectedStockRecord; }
            set
            {
                _selectedStockRecord = value;
                OnPropertyChanged();

                if (_selectedStockRecord != null)
                {
                    InputMedicationId = _selectedStockRecord.MedicationId;
                    InputQuantityAvailable = _selectedStockRecord.QuantityAvailable;
                    InputPricePerUnit = _selectedStockRecord.PricePerUnit;
                    InputState = _selectedStockRecord.State;
                    OnPropertyChanged("InputMedicationId");
                    OnPropertyChanged("InputQuantityAvailable");
                    OnPropertyChanged("InputPricePerUnit");
                    OnPropertyChanged("InputState");
                }
            }
        }

        public string SearchText
        {
            get { return _searchText; }
            set { _searchText = value; OnPropertyChanged(); Search(); }
        }

        // Input polja
        public Guid InputMedicationId { get; set; }
        public int InputQuantityAvailable { get; set; }
        public double InputPricePerUnit { get; set; }
        public StockState InputState { get; set; }

        public ICommand AddCommand { get; }
        public ICommand UpdateCommand { get; }
        public ICommand DeleteCommand { get; }
        public ICommand UndoCommand { get; }
        public ICommand RedoCommand { get; }
        public ICommand SaveCommand { get; }

        private List<StockRecord> _allStockRecords;

        public List<StockState> StockStates { get; }

        private readonly IWcfSyncService _wcfSyncService;
        private ObservableCollection<Medication> _medications;
        public ObservableCollection<Medication> Medications
        {
            get { return _medications; }
            set { _medications = value; OnPropertyChanged(); }
        }

        private Medication _selectedMedicationForRecord;
        public Medication SelectedMedicationForRecord
        {
            get { return _selectedMedicationForRecord; }
            set
            {
                _selectedMedicationForRecord = value;
                OnPropertyChanged();
                if (_selectedMedicationForRecord != null)
                    InputMedicationId = _selectedMedicationForRecord.Id;
            }
        }

        public StockRecordViewModel(IDataService dataService, ILogService logService, IWcfSyncService wcfSyncService)
        {
            _dataService = dataService;
            _logService = logService;
            _wcfSyncService = wcfSyncService;

            // PRVO ucitaj lekove
            _medications = new ObservableCollection<Medication>(_dataService.LoadMedications());

            // ZATIM ucitaj zalihe
            _allStockRecords = _dataService.LoadStockRecords();
            StockRecords = new ObservableCollection<StockRecord>(_allStockRecords);

            AddCommand = new RelayCommand(Add, CanAdd);
            UpdateCommand = new RelayCommand(Update, CanModify);
            DeleteCommand = new RelayCommand(Delete, CanModify);
            UndoCommand = new RelayCommand(Undo, CanUndo);
            RedoCommand = new RelayCommand(Redo, CanRedo);
            SaveCommand = new RelayCommand(Save);

            StockStates = new List<StockState>
    {
        StockState.Sufficient,
        StockState.Low,
        StockState.Critical,
        StockState.Expired
    };

            // SADA osvezi prikaz jer Medications vec postoji
            RefreshDisplayStockRecords();

            _chartViewModel = new ChartViewModel(StockRecords);
            _simulator = new StockStateSimulator(StockRecords, OnSimulatorTick);
            _simulator.Start();
        }

        private void OnSimulatorTick()
        {
            ObservableCollection<StockRecord> temp = StockRecords;
            StockRecords = new ObservableCollection<StockRecord>(temp);
            _chartViewModel.UpdateChart();
            RefreshDisplayStockRecords();
        }
        private bool CanAdd(object parameter)
        {
            return InputMedicationId != Guid.Empty && InputQuantityAvailable >= 0 && InputPricePerUnit >= 0;
        }

        private bool CanModify(object parameter)
        {
            return SelectedStockRecord != null;
        }

        private bool CanUndo(object parameter)
        {
            return _undoStack.Count > 0;
        }

        private bool CanRedo(object parameter)
        {
            return _redoStack.Count > 0;
        }

        private void SaveStateForUndo()
        {
            _undoStack.Push(_allStockRecords.Select(r => new StockRecord
            {
                Id = r.Id,
                MedicationId = r.MedicationId,
                RecordedAt = r.RecordedAt,
                QuantityAvailable = r.QuantityAvailable,
                PricePerUnit = r.PricePerUnit,
                State = r.State
            }).ToList());
            _redoStack.Clear();
        }

        private void Add(object parameter)
        {
            ValidationMessage = string.Empty;

            if (InputMedicationId == Guid.Empty)
            { ValidationMessage = "Medication ID ne sme biti prazan."; return; }

            if (InputQuantityAvailable < 0)
            { ValidationMessage = "Količina ne sme biti negativna."; return; }

            if (InputPricePerUnit <= 0)
            { ValidationMessage = "Cena mora biti veća od 0."; return; }

            SaveStateForUndo();

            StockRecord record = new StockRecord
            {
                Id = Guid.NewGuid(),
                MedicationId = InputMedicationId,
                RecordedAt = DateTime.Now,
                QuantityAvailable = InputQuantityAvailable,
                PricePerUnit = InputPricePerUnit,
                State = InputState
            };

            _allStockRecords.Add(record);
            StockRecords.Add(record);
            _logService.Log(string.Format("Dodat zapis zalihe za lek ID: {0}", record.MedicationId));
            ValidationMessage = string.Empty;
            _wcfSyncService.SyncData(_dataService.LoadMedications(), _allStockRecords);
            RefreshDisplayStockRecords();
        }

        private void Update(object parameter)
        {
            if (!CanModify(parameter)) return;
            if (SelectedStockRecord == null) return;

            SaveStateForUndo();

            int index = _allStockRecords.IndexOf(SelectedStockRecord);
            if (index < 0) return;

            SelectedStockRecord.MedicationId = InputMedicationId;
            SelectedStockRecord.QuantityAvailable = InputQuantityAvailable;
            SelectedStockRecord.PricePerUnit = InputPricePerUnit;
            SelectedStockRecord.State = InputState;

            _logService.Log(string.Format("Izmenjen zapis zalihe ID: {0}", SelectedStockRecord.Id));

            StockRecord temp = SelectedStockRecord;
            StockRecords = new ObservableCollection<StockRecord>(_allStockRecords);
            SelectedStockRecord = temp;
            _wcfSyncService.SyncData(_dataService.LoadMedications(), _allStockRecords);
            RefreshDisplayStockRecords();
        }

        private void Delete(object parameter)
        {
            if (!CanModify(parameter)) return;

            SaveStateForUndo();

            _logService.Log(string.Format("Obrisan zapis zalihe ID: {0}", SelectedStockRecord.Id));
            _allStockRecords.Remove(SelectedStockRecord);
            StockRecords.Remove(SelectedStockRecord);
            SelectedStockRecord = null;
            _wcfSyncService.SyncData(_dataService.LoadMedications(), _allStockRecords);
            RefreshDisplayStockRecords();
        }

        private void Undo(object parameter)
        {
            if (!CanUndo(parameter)) return;

            _redoStack.Push(_allStockRecords.ToList());
            _allStockRecords = _undoStack.Pop();
            StockRecords = new ObservableCollection<StockRecord>(_allStockRecords);
            _logService.Log("Undo akcija izvrsena.");
            RefreshDisplayStockRecords();
        }

        private void Redo(object parameter)
        {
            if (!CanRedo(parameter)) return;

            _undoStack.Push(_allStockRecords.ToList());
            _allStockRecords = _redoStack.Pop();
            StockRecords = new ObservableCollection<StockRecord>(_allStockRecords);
            _logService.Log("Redo akcija izvrsena.");
            RefreshDisplayStockRecords();
        }

        private void Save(object parameter)
        {
            _dataService.SaveStockRecords(_allStockRecords);
            _logService.Log("Podaci o zalihama sacuvani.");
            _wcfSyncService.SyncData(_dataService.LoadMedications(), _allStockRecords);
        }

        private void Search()
        {
            if (string.IsNullOrWhiteSpace(SearchText))
            {
                StockRecords = new ObservableCollection<StockRecord>(_allStockRecords);
                return;
            }

            string search = SearchText.ToLower();
            List<StockRecord> filtered = _allStockRecords.Where(r =>
                r.MedicationId.ToString().ToLower().Contains(search) ||
                r.State.ToString().ToLower().Contains(search) ||
                r.QuantityAvailable.ToString().Contains(search) ||
                r.PricePerUnit.ToString().Contains(search)
            ).ToList();

            StockRecords = new ObservableCollection<StockRecord>(filtered);
        }
        public void RefreshMedications(List<Medication> medications)
        {
            Medications = new ObservableCollection<Medication>(medications);
            RefreshDisplayStockRecords();
        }
        private string GetMedicationName(Guid medicationId)
        {
            Medication med = Medications.FirstOrDefault(m => m.Id == medicationId);
            return med != null ? med.Name : "Nepoznat";
        }
        private void RefreshDisplayStockRecords()
        {
            List<StockRecordDisplay> display = _allStockRecords.Select(r => new StockRecordDisplay
            {
                Id = r.Id,
                MedicationId = r.MedicationId,
                MedicationName = GetMedicationName(r.MedicationId),
                RecordedAt = r.RecordedAt,
                QuantityAvailable = r.QuantityAvailable,
                PricePerUnit = r.PricePerUnit,
                State = r.State
            }).ToList();

            DisplayStockRecords = new ObservableCollection<StockRecordDisplay>(display);
        }

        

    }
}