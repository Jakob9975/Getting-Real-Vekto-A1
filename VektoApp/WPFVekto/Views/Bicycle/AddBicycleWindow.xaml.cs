using System.Windows;
using WPFVekto.ViewModels;

namespace WPFVekto.Views
{
    public partial class AddBicycleWindow : Window
    {
        private EditBicycleViewModel _viewModel;

        public AddBicycleWindow(EditBicycleViewModel viewModel)
        {
            InitializeComponent();
            _viewModel = viewModel;
            DataContext = _viewModel;

            _viewModel.Saved += OnSaved;
        }

        private void OnSaved()
        {
            MessageBox.Show("Cyklen er gemt!", "Gemt", MessageBoxButton.OK, MessageBoxImage.None);
            Close();
        }
    }
}
