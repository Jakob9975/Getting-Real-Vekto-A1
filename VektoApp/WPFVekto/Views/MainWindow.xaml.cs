using System.Windows;
using WPFVekto.ViewModels;
using WPFVekto.Views;

namespace WPFVekto
{
    public partial class MainWindow : Window
    {
        private MainViewModel _mainViewModel;

        public MainWindow()
        {
            InitializeComponent();

            _mainViewModel = new MainViewModel();
            DataContext = _mainViewModel;
        }

        private void viewCustomersButton_Click(object sender, RoutedEventArgs e)
        {
            ViewCustomersWindow window = new ViewCustomersWindow(_mainViewModel.CreateViewCustomersViewModel());
            window.Owner = this;
            window.ShowDialog();
        }

        private void viewBicyclesButton_Click(object sender, RoutedEventArgs e)
        {
            ViewBicyclesWindow window = new ViewBicyclesWindow(_mainViewModel.CreateViewBicyclesViewModel());
            window.Owner = this;
            window.ShowDialog();
        }
    }
}
