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

            _viewModel.CustomerEditorRequested += OpenCustomerEditor;
        }

        private void OpenCustomerEditor(CustomerEditorViewModel editor)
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
