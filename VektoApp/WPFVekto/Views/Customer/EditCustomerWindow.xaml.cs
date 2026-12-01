using System.Windows;
using WPFVekto.ViewModels;

namespace WPFVekto.Views
{
    public partial class EditCustomerWindow : Window
    {
        private CustomerEditorViewModel _viewModel;

        public EditCustomerWindow(CustomerEditorViewModel viewModel)
        {
            InitializeComponent();
            _viewModel = viewModel;
            DataContext = _viewModel;

            _viewModel.Saved += OnSaved;
        }

        private void OnSaved()
        {
            MessageBox.Show("Kunden er opdateret!", "Gemt", MessageBoxButton.OK, MessageBoxImage.None);
            Close();
        }
    }
}
