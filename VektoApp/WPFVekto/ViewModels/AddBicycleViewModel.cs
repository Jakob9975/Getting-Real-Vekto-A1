using System.ComponentModel;
using WPFVekto.Models;

namespace WPFVekto.ViewModels
{
    public class AddBicycleViewModel : INotifyPropertyChanged
    {
        private CustomerRepository customerRepo;
        private BicycleRepository bicycleRepo;

        private List<Customer> customers;
        private bool canSave = false;
        private string customerSearch = "";
        private Customer? selectedCustomer;

        public Bicycle Bicycle { get; } = new();

        public AddBicycleViewModel(CustomerRepository customerRepo, BicycleRepository bicycleRepo)
        {
            this.customerRepo = customerRepo;
            this.bicycleRepo = bicycleRepo;

            customers = customerRepo.CustomerList;

            Bicycle.PropertyChanged += Bicycle_PropertyChanged;
        }

        private void Bicycle_PropertyChanged(object? sender, PropertyChangedEventArgs e)
        {
            CanSave = AllowSaving();
        }

        public List<Customer> Customers
        {
            get { return customers; }
            private set
            {
                customers = value;
                OnPropertyChanged(nameof(Customers));
            }
        }

        public Customer? SelectedCustomer
        {
            get { return selectedCustomer; }
            set
            {
                if (selectedCustomer != value)
                {
                    selectedCustomer = value;
                    Bicycle.Owner = value;
                    OnPropertyChanged(nameof(SelectedCustomer));
                }
            }
        }

        public bool CanSave
        {
            get { return canSave; }
            private set
            {
                if (canSave != value)
                {
                    canSave = value;
                    OnPropertyChanged(nameof(CanSave));
                }
            }
        }

        public string CustomerSearch
        {
            get { return customerSearch; }
            set
            {
                if (customerSearch != value)
                {
                    customerSearch = value;
                    OnPropertyChanged(nameof(CustomerSearch));
                    FilterCustomers();
                }
            }
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged(string? propertyName = null)
        {
            if (PropertyChanged != null)
            {
                PropertyChanged(this, new PropertyChangedEventArgs(propertyName));
            }
        }

        private void FilterCustomers()
        {
            List<Customer> filtered = new List<Customer>();

            foreach (Customer customer in customerRepo.CustomerList)
            {
                if (customer.Name.Contains(customerSearch, StringComparison.OrdinalIgnoreCase)
                    || customer.PhoneNumber.Contains(customerSearch, StringComparison.OrdinalIgnoreCase))
                {
                    filtered.Add(customer);
                }
            }

            Customers = filtered;
        }

        public bool AllowSaving()
        {
            return !string.IsNullOrWhiteSpace(Bicycle.Make)
                && !string.IsNullOrWhiteSpace(Bicycle.Model)
                && Bicycle.Owner != null;
        }

        public void Save()
        {
            if (CanSave)
            {
                bicycleRepo.CreateBicycle(Bicycle);
            }
        }
    }
}