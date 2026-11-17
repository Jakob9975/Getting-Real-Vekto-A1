

using System.Collections.ObjectModel;
using System.ComponentModel;
using WPFVekto.Models;

namespace WPFVekto.ViewModels
{
    public class ViewCustomersViewModel : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged(string propertyName = null)
        {
            if (PropertyChanged != null)
            {
                PropertyChanged(this, new PropertyChangedEventArgs(propertyName));
            }
        }
        private CustomerRepository customerRepo { get; }
        private ObservableCollection<Customer> customers;
        public ObservableCollection<Customer> Customers
        {
            get { return customers; }
            set
            {
                customers = value;
                OnPropertyChanged(nameof(Customers));
            }
        }

        public Customer SelectedCustomer { get; set; }
        public string SelectedCustomerName
        {
            get { return SelectedCustomer.Name; }
        }
        public string SelectedCustomerPhoneNumber
        {
            get { return SelectedCustomer.PhoneNumber; }
        }

        private string customerSearch = "";
        public string CustomerSearch {
            get { return customerSearch; }
            set
            {
                customerSearch = value;
                OnPropertyChanged(nameof(CustomerSearch));
                FilterCustomers();
            }
        }

        public ViewCustomersViewModel(CustomerRepository customerRepo)
        {
            this.customerRepo = customerRepo;

            Customers = customerRepo.CustomerList;
        }

        private void FilterCustomers()
        {
            if (string.IsNullOrWhiteSpace(customerSearch))
            {
                Customers = customerRepo.CustomerList;
                return;
            }

            ObservableCollection<Customer> matchingCustomers = new();

            foreach (Customer customer in customerRepo.FindCustomer(customerSearch))
            {
                matchingCustomers.Add(customer);
            }

            Customers = matchingCustomers;
        }
    }
}
