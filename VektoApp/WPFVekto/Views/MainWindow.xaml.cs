using System.ComponentModel;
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

            // Subscribes to the Closing event of MainWindow, so the lambda
            // expression calls SaveAll() when the window is closing.
            //
            // If you are confused by this, think back to the exercises
            // we did with lambda expressions and anonymous delegates.
            //
            // Since neither of the two expected parameters
            // (object sender and CancelEventArgs e) is needed,
            // we discard them using _, _.
            Closing += (_, _) => _mainViewModel.SaveAll();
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
