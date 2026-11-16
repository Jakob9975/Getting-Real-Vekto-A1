using System.Windows;
using WPFVekto.Models;
using WPFVekto.ViewModels;

namespace WPFVekto.Views
{
    /// <summary>
    /// Interaction logic for AddCustomerWindow.xaml
    /// </summary>
    public partial class AddCustomerWindow : Window
    {
        private AddCustomerViewModel viewModel;

        public AddCustomerWindow(CustomerRepository customerRepository)
        {
            InitializeComponent();
            viewModel = new AddCustomerViewModel(customerRepository);
            DataContext = viewModel;
        }

        private void saveBtn_Click(object sender, RoutedEventArgs e)
        {
            viewModel.EnterCustomerDetails(viewModel.TextBoxName, viewModel.TextBoxPhone);
            Close();
            MessageBox.Show("Kunden er gemt!", "Gemt", MessageBoxButton.OK, MessageBoxImage.None);
        }
    }
}