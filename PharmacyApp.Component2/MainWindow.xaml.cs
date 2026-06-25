using System.Windows;
using PharmacyApp.Component2.ViewModels;

namespace PharmacyApp.Component2
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            DataContext = new MainViewModel();
        }
    }
}