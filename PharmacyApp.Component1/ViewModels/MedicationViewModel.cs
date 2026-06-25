using PharmacyApp.Component1.Helpers;
using PharmacyApp.Component1.Interfaces;
using PharmacyApp.Component1.Models;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows.Input;

namespace PharmacyApp.Component1.ViewModels
{
    public class MedicationViewModel : BaseViewModel
    {
        private readonly IDataService _dataService;
        private readonly ILogService _logService;

        private ObservableCollection<Medication> _medications;
        private Medication _selectedMedication;
        private string _searchText;

        private string _validationMessage;
        public string ValidationMessage
        {
            get { return _validationMessage; }
            set { _validationMessage = value; OnPropertyChanged(); }
        }

        // Undo/Redo stekovi
        private readonly Stack<List<Medication>> _undoStack = new Stack<List<Medication>>();
        private readonly Stack<List<Medication>> _redoStack = new Stack<List<Medication>>();

        public ObservableCollection<Medication> Medications
        {
            get { return _medications; }
            set { _medications = value; OnPropertyChanged(); }
        }

        private readonly IWcfSyncService _wcfSyncService;

        public Medication SelectedMedication
        {
            get { return _selectedMedication; }
            set
            {
                _selectedMedication = value;
                OnPropertyChanged();

                if (_selectedMedication != null)
                {
                    InputName = _selectedMedication.Name;
                    InputManufacturer = _selectedMedication.Manufacturer;
                    InputActiveIngredient = _selectedMedication.ActiveIngredient;
                    InputCategory = _selectedMedication.Category;
                    InputRequiresPrescription = _selectedMedication.RequiresPrescription;
                    OnPropertyChanged("InputName");
                    OnPropertyChanged("InputManufacturer");
                    OnPropertyChanged("InputActiveIngredient");
                    OnPropertyChanged("InputCategory");
                    OnPropertyChanged("InputRequiresPrescription");
                }
            }
        }

        public string SearchText
        {
            get { return _searchText; }
            set { _searchText = value; OnPropertyChanged(); Search(); }
        }

        // Polja za dodavanje/izmenu
        public string InputName { get; set; }
        public string InputManufacturer { get; set; }
        public string InputActiveIngredient { get; set; }
        public string InputCategory { get; set; }
        public bool InputRequiresPrescription { get; set; }

        public ICommand AddCommand { get; }
        public ICommand UpdateCommand { get; }
        public ICommand DeleteCommand { get; }
        public ICommand UndoCommand { get; }
        public ICommand RedoCommand { get; }
        public ICommand SaveCommand { get; }

        private List<Medication> _allMedications;
        public event Action<List<Medication>> DataChanged;
        public MedicationViewModel(IDataService dataService, ILogService logService, IWcfSyncService wcfSyncService)
        {
            _dataService = dataService;
            _logService = logService;
            _wcfSyncService = wcfSyncService;

            _allMedications = _dataService.LoadMedications();
            Medications = new ObservableCollection<Medication>(_allMedications);

            AddCommand = new RelayCommand(Add, CanAdd);
            UpdateCommand = new RelayCommand(Update, CanModify);
            DeleteCommand = new RelayCommand(Delete, CanModify);
            UndoCommand = new RelayCommand(Undo, CanUndo);
            RedoCommand = new RelayCommand(Redo, CanRedo);
            SaveCommand = new RelayCommand(Save);
        }

        private bool CanAdd(object parameter)
        {
            return !string.IsNullOrWhiteSpace(InputName) &&
                   !string.IsNullOrWhiteSpace(InputManufacturer) &&
                   !string.IsNullOrWhiteSpace(InputActiveIngredient) &&
                   !string.IsNullOrWhiteSpace(InputCategory);
        }

        private bool CanModify(object parameter)
        {
            return SelectedMedication != null;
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
            _undoStack.Push(_allMedications.Select(m => new Medication
            {
                Id = m.Id,
                Name = m.Name,
                Manufacturer = m.Manufacturer,
                ActiveIngredient = m.ActiveIngredient,
                Category = m.Category,
                RequiresPrescription = m.RequiresPrescription
            }).ToList());
            _redoStack.Clear();
        }

        private void Add(object parameter)
        {
            ValidationMessage = string.Empty;

            if (string.IsNullOrWhiteSpace(InputName))
            { ValidationMessage = "Naziv ne sme biti prazan."; return; }

            if (InputName.Length < 2)
            { ValidationMessage = "Naziv mora imati najmanje 2 karaktera."; return; }

            if (string.IsNullOrWhiteSpace(InputManufacturer))
            { ValidationMessage = "Proizvođač ne sme biti prazan."; return; }

            if (string.IsNullOrWhiteSpace(InputActiveIngredient))
            { ValidationMessage = "Aktivna supstanca ne sme biti prazna."; return; }

            if (string.IsNullOrWhiteSpace(InputCategory))
            { ValidationMessage = "Kategorija ne sme biti prazna."; return; }

            SaveStateForUndo();

            Medication medication = new Medication
            {
                Id = Guid.NewGuid(),
                Name = InputName,
                Manufacturer = InputManufacturer,
                ActiveIngredient = InputActiveIngredient,
                Category = InputCategory,
                RequiresPrescription = InputRequiresPrescription
            };

            _allMedications.Add(medication);
            Medications.Add(medication);
            _logService.Log(string.Format("Dodat lek: {0}", medication.Name));
            ValidationMessage = string.Empty;
            _wcfSyncService.SyncData(_allMedications, _dataService.LoadStockRecords());
            DataChanged?.Invoke(_allMedications.ToList());
        }

        private void Update(object parameter)
        {
            ValidationMessage = string.Empty;

            if (string.IsNullOrWhiteSpace(InputName))
            { ValidationMessage = "Naziv ne sme biti prazan."; return; }

            if (string.IsNullOrWhiteSpace(InputManufacturer))
            { ValidationMessage = "Proizvođač ne sme biti prazan."; return; }

            if (string.IsNullOrWhiteSpace(InputActiveIngredient))
            { ValidationMessage = "Aktivna supstanca ne sme biti prazna."; return; }

            if (string.IsNullOrWhiteSpace(InputCategory))
            { ValidationMessage = "Kategorija ne sme biti prazna."; return; }

            if (!CanModify(parameter)) return;
            if (SelectedMedication == null) return;

            SaveStateForUndo();

            int index = _allMedications.IndexOf(SelectedMedication);
            if (index < 0) return;

            SelectedMedication.Name = InputName;
            SelectedMedication.Manufacturer = InputManufacturer;
            SelectedMedication.ActiveIngredient = InputActiveIngredient;
            SelectedMedication.Category = InputCategory;
            SelectedMedication.RequiresPrescription = InputRequiresPrescription;

            _logService.Log(string.Format("Izmenjen lek: {0}", SelectedMedication.Name));

            Medication temp = SelectedMedication;
            Medications = new ObservableCollection<Medication>(_allMedications);
            SelectedMedication = temp;
            ValidationMessage = string.Empty;
            _wcfSyncService.SyncData(_allMedications, _dataService.LoadStockRecords());
            DataChanged?.Invoke(_allMedications.ToList());
        }

        private void Delete(object parameter)
        {
            if (!CanModify(parameter)) return;

            SaveStateForUndo();

            _logService.Log(string.Format("Obrisan lek: {0}", SelectedMedication.Name));
            _allMedications.Remove(SelectedMedication);
            Medications.Remove(SelectedMedication);
            SelectedMedication = null;
            _wcfSyncService.SyncData(_allMedications, _dataService.LoadStockRecords());
            DataChanged?.Invoke(_allMedications.ToList());
        }

        private void Undo(object parameter)
        {
            if (!CanUndo(parameter)) return;

            _redoStack.Push(_allMedications.ToList());
            _allMedications = _undoStack.Pop();
            Medications = new ObservableCollection<Medication>(_allMedications);
            _logService.Log("Undo akcija izvrsena.");
        }

        private void Redo(object parameter)
        {
            if (!CanRedo(parameter)) return;

            _undoStack.Push(_allMedications.ToList());
            _allMedications = _redoStack.Pop();
            Medications = new ObservableCollection<Medication>(_allMedications);
            _logService.Log("Redo akcija izvrsena.");
        }

        private void Save(object parameter)
        {
            _dataService.SaveMedications(_allMedications);
            _logService.Log("Podaci o lekovima sacuvani.");
            _wcfSyncService.SyncData(_allMedications, _dataService.LoadStockRecords());
        }

        private void Search()
        {
            if (string.IsNullOrWhiteSpace(SearchText))
            {
                Medications = new ObservableCollection<Medication>(_allMedications);
                return;
            }

            string search = SearchText.ToLower();
            List<Medication> filtered = _allMedications.Where(m =>
                m.Name.ToLower().Contains(search) ||
                m.Manufacturer.ToLower().Contains(search) ||
                m.ActiveIngredient.ToLower().Contains(search) ||
                m.Category.ToLower().Contains(search)
            ).ToList();

            Medications = new ObservableCollection<Medication>(filtered);
        }
    }
}