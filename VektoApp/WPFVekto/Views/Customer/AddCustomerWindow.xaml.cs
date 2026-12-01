using System.Windows;
using WPFVekto.ViewModels;

namespace WPFVekto.Views
{
    /// <summary>
    /// Interaction logic for AddCustomerWindow.xaml
    /// </summary>
    public partial class AddCustomerWindow : Window
    {
        public EditCustomerViewModel AddCustomerViewModel = new();

        public AddCustomerWindow()
        {
            InitializeComponent();
            DataContext = AddCustomerViewModel;
        }

        private void saveBtn_Click(object sender, RoutedEventArgs e)
        {
            AddCustomerViewModel.EnterCustomerDetails(AddCustomerViewModel.TextBoxName, AddCustomerViewModel.TextBoxPhone);
            Close();
            MessageBox.Show("Kunden er gemt!", "Gemt", MessageBoxButton.OK, MessageBoxImage.None);
        }
    }
}