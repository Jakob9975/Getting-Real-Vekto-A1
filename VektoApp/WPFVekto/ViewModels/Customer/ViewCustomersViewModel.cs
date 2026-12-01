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

        public event Action<CustomerEditorViewModel>? CustomerEditorRequested;

        public ViewCustomersViewModel(CustomerRepository customerRepo)
        {
            _customerRepo = customerRepo;
            CustomerList = new CustomerListViewModel(customerRepo);
        }

        public CustomerEditorViewModel CreateCustomerEditorViewModel(CustomerItemViewModel? customerItem = null)
        {
            if (customerItem == null)
            {
                return new CustomerEditorViewModel(_customerRepo);
            }

            CustomerEditorViewModel editor = new CustomerEditorViewModel(_customerRepo, customerItem.Customer);

            editor.Saved += customerItem.Refresh;

            return editor;
        }

        public void OpenCustomerEditor(CustomerItemViewModel? customerItem = null)
        {
            CustomerEditorViewModel editor = CreateCustomerEditorViewModel(customerItem);

            if (CustomerEditorRequested != null)
            {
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
