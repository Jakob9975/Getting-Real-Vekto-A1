using System.Collections.ObjectModel;
using System.Collections.Specialized;
using WPFVekto.Models;

namespace WPFVekto.ViewModels
{
    // Reusable "searchable customer list". It is the one place where CustomerItemViewModels are created.
    // A ViewModel that needs a customer list (e.g. ViewCustomersViewModel, later EditBicycleViewModel)
    // gets its own instance as a property (composition), and the View binds to
    // CustomerList.Customers, CustomerList.SelectedCustomer and CustomerList.CustomerSearch.
    public class CustomerListViewModel : ViewModelBase
    {
        private CustomerRepository _customerRepo;
        private CustomerItemViewModel? _selectedCustomer;   // "?" = null when nothing is selected
        private string _customerSearch = "";

        // {readOnly}: the collection is never replaced, only cleared and refilled (see FilterCustomers)
        public ObservableCollection<CustomerItemViewModel> Customers { get; }

        public CustomerItemViewModel? SelectedCustomer
        {
            get { return _selectedCustomer; }
            set
            {
                _selectedCustomer = value;
                OnPropertyChanged();
            }
        }

        public string CustomerSearch
        {
            get { return _customerSearch; }
            set
            {
                _customerSearch = value;
                OnPropertyChanged();
                FilterCustomers();
            }
        }

        public CustomerListViewModel(CustomerRepository customerRepo)
        {
            _customerRepo = customerRepo;
            Customers = new ObservableCollection<CustomerItemViewModel>();

            // Subscribe to the repository's list: when a customer is added/removed,
            // OnCustomersChanged is called and the list is rebuilt.
            _customerRepo.CustomerList.CollectionChanged += OnCustomersChanged;

            FilterCustomers();
        }

        // Event handler for CustomerList.CollectionChanged.
        // "object?" = the sender may be null (that is how .NET declares this event).
        private void OnCustomersChanged(object? sender, NotifyCollectionChangedEventArgs e)
        {
            FilterCustomers();
        }

        // Rebuilds Customers with an item ViewModel for each customer matching the search text
        private void FilterCustomers()
        {
            Customers.Clear();
            SelectedCustomer = null;   // the old selected item is no longer in the list

            foreach (Customer customer in _customerRepo.FindCustomer(_customerSearch))
            {
                Customers.Add(new CustomerItemViewModel(customer));
            }
        }
    }
}
