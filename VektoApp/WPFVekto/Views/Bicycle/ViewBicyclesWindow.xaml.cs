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

            // Subscribe to the ViewModel's event so when an editor is requested via command, OpenBicycleEditor below is called with it
            _viewModel.BicycleEditorRequested += OpenBicycleEditor;
        }

        // EditBicycleWindow when editing an existing bicycle, otherwise AddBicycleWindow
        private void OpenBicycleEditor(EditBicycleViewModel editor)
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
