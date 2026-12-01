using System.Windows;
using WPFVekto.ViewModels;

namespace WPFVekto.Views
{
    public partial class ViewBicyclesWindow : Window
    {
        private ViewBicyclesViewModel _viewModel;

        public ViewBicyclesWindow(ViewBicyclesViewModel viewModel)
        {
            InitializeComponent();
            _viewModel = viewModel;
            DataContext = _viewModel;

            _viewModel.BicycleEditorRequested += OpenBicycleEditor;
        }

        private void OpenBicycleEditor(BicycleEditorViewModel editor)
        {
            Window window;
            if (editor.IsEditing)
            {
                window = new EditBicycleWindow(editor);
            }
            else
            {
                window = new AddBicycleWindow(editor);
            }

            window.Owner = this;
            window.ShowDialog();
        }
    }
}
