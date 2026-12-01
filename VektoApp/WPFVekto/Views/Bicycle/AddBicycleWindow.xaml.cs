using System.Windows;
using WPFVekto.ViewModels;

namespace WPFVekto.Views
{
    public partial class AddBicycleWindow : Window
    {
        private BicycleEditorViewModel _viewModel;

        public AddBicycleWindow(BicycleEditorViewModel viewModel)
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
