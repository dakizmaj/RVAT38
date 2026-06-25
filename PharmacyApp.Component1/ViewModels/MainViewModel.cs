using PharmacyApp.Component1.Helpers;

namespace PharmacyApp.Component1.ViewModels
{
    public class MainViewModel : BaseViewModel
    {
        public MedicationViewModel MedicationViewModel { get; }
        public StockRecordViewModel StockRecordViewModel { get; }

        public MainViewModel(MedicationViewModel medicationViewModel, StockRecordViewModel stockRecordViewModel)
        {
            MedicationViewModel = medicationViewModel;
            StockRecordViewModel = stockRecordViewModel;
        }
    }
}