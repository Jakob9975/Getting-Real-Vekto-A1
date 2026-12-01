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

            _customerRepo.CustomerList.CollectionChanged += OnCustomersChanged;

            FilterCustomers();
        }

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
