using System.Collections.ObjectModel;
using System.Collections.Specialized;
using WPFVekto.Models;

namespace WPFVekto.ViewModels
{
    public class CustomerListViewModel : ViewModelBase
    {
        private CustomerRepository _customerRepo;
        private CustomerItemViewModel? _selectedCustomer;
        private string _customerSearch = "";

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

            // Subscribes OnCustomersChanged to CollectionChanged so whenver the Repo list is changed the method will be called so we always display the correct list items
            // This is required since we use a ViewModel wrapper for model objects.
            _customerRepo.CustomerList.CollectionChanged += OnCustomersChanged;

            FilterCustomers();
        }

        // Method required to work with the built-in ObservableCollection.CollectionChanged event
        private void OnCustomersChanged(object? sender, NotifyCollectionChangedEventArgs e)
        {
            FilterCustomers();
        }

        private void FilterCustomers()
        {
            Customers.Clear();
            SelectedCustomer = null;

            foreach (Customer customer in _customerRepo.FindCustomer(_customerSearch))
            {
                Customers.Add(new CustomerItemViewModel(customer));
            }
        }
    }
}
