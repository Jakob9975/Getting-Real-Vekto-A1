using System.Windows;
using WPFVekto.ViewModels;
using WPFVekto.Views;

namespace WPFVekto
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private MainViewModel mainViewModel;


        public MainWindow()
        {
            InitializeComponent();

            mainViewModel = new MainViewModel();
            DataContext = mainViewModel;           
        }

        private void addCustomerBtn_Click(object sender, RoutedEventArgs e)
        {
            AddCustomerWindow window = new();
            window.AddCustomerViewModel.SetRepository(mainViewModel.CustomerRepo);

            window.ShowDialog();
          
        }

        private void addBicycleBtn_Click(object sender, RoutedEventArgs e)
        {
            AddBicycleWindow window = new();
            window.AddBicycleViewModel.SetRepository(mainViewModel.CustomerRepo, mainViewModel.BicycleRepo);

            window.ShowDialog();
           
        }

        private void viewCustomerButton_Click(object sender, RoutedEventArgs e)
        {
            ViewCustomersWindow window = new();
            window.ViewCustomersViewModel.SetRepository(mainViewModel.CustomerRepo);

            window.ShowDialog();

        }
    }
}