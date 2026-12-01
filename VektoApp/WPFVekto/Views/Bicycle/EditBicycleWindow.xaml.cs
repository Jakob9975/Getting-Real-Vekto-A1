using System.Windows;
using WPFVekto.ViewModels;

namespace WPFVekto.Views
{
    public partial class EditBicycleWindow : Window
    {
        private BicycleEditorViewModel _viewModel;

        public EditBicycleWindow(BicycleEditorViewModel viewModel)
        {
            InitializeComponent();
            _viewModel = viewModel;
            DataContext = _viewModel;

            _viewModel.Saved += OnSaved;
        }

        private void OnSaved()
        {
            MessageBox.Show("Cyklen er opdateret!", "Gemt", MessageBoxButton.OK, MessageBoxImage.None);
            Close();
        }
    }
}
