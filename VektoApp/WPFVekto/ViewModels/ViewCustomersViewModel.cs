

using System.Collections.ObjectModel;
using System.ComponentModel;
using WPFVekto.Models;

namespace WPFVekto.ViewModels
{
    public class ViewCustomersViewModel : INotifyPropertyChanged
    {
        // Interface implementation
        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged(string propertyName = null)
        {
            if (PropertyChanged != null)
            {
                PropertyChanged(this, new PropertyChangedEventArgs(propertyName));
            }
        }

        // Fields
        public CustomerRepository CustomerRepo { get; set; }

        // Properties
        private ObservableCollection<Customer> _customers;
        public ObservableCollection<Customer> Customers
        {
            get { return _customers; }
            set
            {
                _customers = value;
                OnPropertyChanged(nameof(Customers));
            }
        }

        public Customer SelectedCustomer 
        { 
            get 
            { 
                return _selectedCustomer;
            }
            
            set 
            { 
                _selectedCustomer = value; 
                OnPropertyChanged(nameof(SelectedCustomer)); 
                OnPropertyChanged(nameof(SelectedCustomerName));  
                OnPropertyChanged(nameof(SelectedCustomerPhoneNumber)); 
            } 
        }
        private Customer _selectedCustomer;

        public string SelectedCustomerName
        {
            get { if (SelectedCustomer == null) return ""; return SelectedCustomer.Name; }
        }
        public string SelectedCustomerPhoneNumber
        {
            get { if (SelectedCustomer == null) return ""; return SelectedCustomer.PhoneNumber; }
        }

        private string _customerSearch = "";
        public string CustomerSearch {
            get { return _customerSearch; }
            set
            {
                _customerSearch = value;
                OnPropertyChanged(nameof(CustomerSearch));
                FilterCustomers();
            }
        }

        // Methods
        public void SetRepository(CustomerRepository customerRepository)
        {
            CustomerRepo = customerRepository;

            Customers = CustomerRepo.CustomerList;
        }

        private void FilterCustomers()
        {
            if (string.IsNullOrWhiteSpace(_customerSearch))
            {
                Customers = CustomerRepo.CustomerList;
                return;
            }

            ObservableCollection<Customer> matchingCustomers = new();

            foreach (Customer customer in CustomerRepo.FindCustomer(_customerSearch))
            {
                matchingCustomers.Add(customer);
            }

            Customers = matchingCustomers;
        }
    }
}
