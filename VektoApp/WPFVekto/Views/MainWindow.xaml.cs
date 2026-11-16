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
            AddCustomerWindow window = new(mainViewModel.CustomerRepo);

            if (window.ShowDialog() == false)
            {
                MessageBox.Show("Kunden er gemt!", "Gemt", MessageBoxButton.OK, MessageBoxImage.None);
            }
        }

        private void addBicycleBtn_Click(object sender, RoutedEventArgs e)
        {
            AddBicycleWindow window = new(mainViewModel.CustomerRepo, mainViewModel.BicycleRepo);

            if (window.ShowDialog() == false)
            {
                MessageBox.Show("Cyklen er gemt!", "Gemt", MessageBoxButton.OK, MessageBoxImage.None);
            }
        }

        private void viewCustomerButton_Click(object sender, RoutedEventArgs e)
        {
            ViewCustomersWindow window = new(mainViewModel.CustomerRepo);

            window.ShowDialog();

        }
    }
}