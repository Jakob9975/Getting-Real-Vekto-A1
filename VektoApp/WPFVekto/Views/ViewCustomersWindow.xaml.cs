using System.Windows;
using WPFVekto.Models;
using WPFVekto.ViewModels;

namespace WPFVekto.Views
{
    /// <summary>
    /// Interaction logic for ViewCustomersWindow.xaml
    /// </summary>
    public partial class ViewCustomersWindow : Window
    {
        private ViewCustomersViewModel viewModel;
        public ViewCustomersWindow(CustomerRepository customerRepository)
        {
            InitializeComponent();

            viewModel = new ViewCustomersViewModel(customerRepository);
            DataContext = viewModel;
        }

        private void addCustomerButton_Click(object sender, RoutedEventArgs e)
        {
            AddCustomerWindow window = new(viewModel.CustomerRepo);

            if (window.ShowDialog() == false)
            {
                viewModel.Customers.Add(viewModel.CustomerRepo.CustomerList.LastOrDefault());
                MessageBox.Show("Kunden er gemt!", "Gemt", MessageBoxButton.OK, MessageBoxImage.None);
            }
        }
    }
}
