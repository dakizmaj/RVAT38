using System.Windows.Controls;
using PharmacyApp.Component1.ViewModels;

namespace PharmacyApp.Component1.Views
{
    public partial class MedicationView : UserControl
    {
        public MedicationView(MedicationViewModel viewModel)
        {
            InitializeComponent();
            DataContext = viewModel;
        }
    }
}