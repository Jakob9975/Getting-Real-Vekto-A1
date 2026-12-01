using System.Windows;
using WPFVekto.ViewModels;

namespace WPFVekto.Views
{
    public partial class AddCustomerWindow : Window
    {
        private CustomerEditorViewModel _viewModel;

        public AddCustomerWindow(CustomerEditorViewModel viewModel)
        {
            InitializeComponent();
            _viewModel = viewModel;
            DataContext = _viewModel;

            _viewModel.Saved += OnSaved;
        }

        private void OnSaved()
        {
            MessageBox.Show("Kunden er gemt!", "Gemt", MessageBoxButton.OK, MessageBoxImage.None);
            Close();
        }
    }
}
