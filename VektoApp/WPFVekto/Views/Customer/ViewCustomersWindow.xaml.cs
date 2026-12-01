using System.Windows;
using WPFVekto.ViewModels;

namespace WPFVekto.Views
{
    public partial class ViewCustomersWindow : Window
    {
        private ViewCustomersViewModel _viewModel;

        public ViewCustomersWindow(ViewCustomersViewModel viewModel)
        {
            InitializeComponent();
            _viewModel = viewModel;
            DataContext = _viewModel;

            // Subscribe to the ViewModel's event so when an editor is requested via command, OpenCustomerEditor below is called with it
            _viewModel.CustomerEditorRequested += OpenCustomerEditor;
        }

        // EditCustomerWindow when editing an existing customer, otherwise AddCustomerWindow
        private void OpenCustomerEditor(EditCustomerViewModel editor)
        {
            Window window;
            if (editor.IsEditing)
            {
                window = new EditCustomerWindow(editor);
            }
            else
            {
                window = new AddCustomerWindow(editor);
            }

            window.Owner = this;
            window.ShowDialog();
        }
    }
}
