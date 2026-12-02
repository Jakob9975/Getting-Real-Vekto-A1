using System.Windows.Input;
using WPFVekto.Commands;
using WPFVekto.Models;

namespace WPFVekto.ViewModels
{
    public class ViewCustomersViewModel : ViewModelBase
    {
        private CustomerRepository _customerRepo;

        public CustomerListViewModel CustomerList { get; }

        public ICommand AddCustomerCommand { get; } = new AddCustomerCommand();
        public ICommand EditCustomerCommand { get; } = new EditCustomerCommand();
        public ICommand DeleteCustomerCommand { get; } = new DeleteCustomerCommand();

        // A publisher that the related winodws subscrive to
        public event Action<EditCustomerViewModel>? CustomerEditorRequested;

        public ViewCustomersViewModel(CustomerRepository customerRepo)
        {
            _customerRepo = customerRepo;
            CustomerList = new CustomerListViewModel(customerRepo);
        }

        public EditCustomerViewModel CreateCustomerEditorViewModel(CustomerItemViewModel? customerItem = null)
        {
            if (customerItem == null)
            {
                return new EditCustomerViewModel(_customerRepo);
            }

            EditCustomerViewModel editor = new EditCustomerViewModel(_customerRepo, customerItem.Customer);

            // Subscrive the ItemViewModel Refresh method to the VM Saved event so the information inside the item gets updated on save
            editor.Saved += customerItem.Refresh;

            return editor;
        }

        // Called by AddCustomerCommand and EditCustomerCommand.
        // Creates the editor and raises CustomerEditorRequested
        public void OpenCustomerEditor(CustomerItemViewModel? customerItem = null)
        {
            EditCustomerViewModel editor = CreateCustomerEditorViewModel(customerItem);

            
            if (CustomerEditorRequested != null)
            {
                // Raising the event calls subscribed methods with the editor (ViewCustomersWindow.OpenCustomerEditor).
                CustomerEditorRequested(editor);
            }
        }

        public void DeleteSelectedCustomer()
        {
            if (CustomerList.SelectedCustomer != null)
            {
                _customerRepo.DeleteCustomer(CustomerList.SelectedCustomer.Customer);
            }
        }
    }
}
