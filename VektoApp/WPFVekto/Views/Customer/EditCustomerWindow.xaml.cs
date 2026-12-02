using System.Windows;
using WPFVekto.ViewModels;

namespace WPFVekto.Views
{
    public partial class EditCustomerWindow : Window
    {
        private EditCustomerViewModel _viewModel;

        public EditCustomerWindow(EditCustomerViewModel viewModel)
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
