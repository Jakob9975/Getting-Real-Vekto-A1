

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
        public CustomerRepository CustomerRepo { get; }
        public ObservableCollection<Customer> Customers { get; } = new ObservableCollection<Customer>();

        public Customer SelectedCustomer { get; set; }
        public string SelectedCustomerName
        {
            get { return SelectedCustomer.Name; }
        }
        public string SelectedCustomerPhoneNumber
        {
            get { return SelectedCustomer.PhoneNumber; }
        }

        private string customerSearch;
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
            CustomerRepo = customerRepo;

            foreach (Customer customer in customerRepo.CustomerList)
            {
                Customers.Add(customer);
            }
        }

        private void FilterCustomers()
        {
            Customers.Clear();

            foreach (Customer customer in CustomerRepo.FindCustomer(customerSearch))
            {
                Customers.Add(customer);
            }
        }
    }
}
