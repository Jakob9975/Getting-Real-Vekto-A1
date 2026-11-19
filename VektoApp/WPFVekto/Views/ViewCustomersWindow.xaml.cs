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
        private CustomerRepository customerRepository;

        public ViewCustomersWindow(CustomerRepository customerRepository)
        {
            InitializeComponent();

            this.customerRepository = customerRepository;
            viewModel = new ViewCustomersViewModel(customerRepository);
            DataContext = viewModel;
        }

        private void addCustomerButton_Click(object sender, RoutedEventArgs e)
        {
            AddCustomerWindow window = new(customerRepository);

            if (window.ShowDialog() == false)
            {
                MessageBox.Show("Kunden er gemt!", "Gemt", MessageBoxButton.OK, MessageBoxImage.None);
            }
        }
    }
}
