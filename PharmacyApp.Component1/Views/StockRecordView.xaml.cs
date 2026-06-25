using System.Windows.Controls;
using PharmacyApp.Component1.ViewModels;

namespace PharmacyApp.Component1.Views
{
    public partial class StockRecordView : UserControl
    {
        public StockRecordView(StockRecordViewModel viewModel)
        {
            InitializeComponent();
            DataContext = viewModel;
        }
    }
}