using System.Windows;
using System.Windows.Controls;
using PharmacyApp.Component1.ViewModels;
using PharmacyApp.Component1.Views;

namespace PharmacyApp.Component1
{
    public partial class MainWindow : Window
    {
        public MainWindow(MedicationViewModel medicationViewModel, StockRecordViewModel stockRecordViewModel)
        {
            InitializeComponent();

            medicationViewModel.DataChanged += (medications) =>
            {
                stockRecordViewModel.RefreshMedications(medications);
            };

            MedicationTab.Content = new MedicationView(medicationViewModel);
            StockRecordTab.Content = new StockRecordView(stockRecordViewModel);
        }
    }
}