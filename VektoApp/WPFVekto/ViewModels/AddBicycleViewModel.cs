using System.Collections.ObjectModel;
using System.ComponentModel;
using WPFVekto.Models;

namespace WPFVekto.ViewModels
{
    public class AddBicycleViewModel : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged(string propertyName = null)
        {
            if (PropertyChanged != null)
            {
                PropertyChanged(this, new PropertyChangedEventArgs(propertyName));
            }
        }

        private CustomerRepository customerRepo;
        private BicycleRepository bicycleRepo;

        private Bicycle bicycle = new Bicycle();
        private bool canSave = false;    

        public ObservableCollection<Customer> Customers { get; } = new ObservableCollection<Customer>();

        public string Make
        {
            get { return bicycle.Make; }
            set
            {
                bicycle.Make = value;
                OnPropertyChanged(nameof(Make));
                CanSave = AllowSaving();
            }
        }

        public string Model
        {
            get { return bicycle.Model; }
            set
            {
                bicycle.Model = value;
                OnPropertyChanged(nameof(Model));
                CanSave = AllowSaving();
            }
        }

        public Customer Owner
        {
            get { return bicycle.Owner; }
            set
            {
                bicycle.Owner = value;
                OnPropertyChanged(nameof(Owner));
                CanSave = AllowSaving();
            }
        }

        public AddBicycleViewModel(CustomerRepository customerRepo, BicycleRepository bicycleRepo)
        {
            this.customerRepo = customerRepo;
            this.bicycleRepo = bicycleRepo;

            foreach (Customer customer in customerRepo.CustomerList)
            {
                Customers.Add(customer);
            }
        }

        private Customer? selectedCustomer;
        public Customer? SelectedCustomer
        {
            get { return selectedCustomer; }
            set
            {
                if (selectedCustomer != value)
                {
                    selectedCustomer = value;
                    OnPropertyChanged(nameof(SelectedCustomer));
                    Owner = value;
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

        private string customerSearch = "";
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

        private void FilterCustomers()
        {
            Customers.Clear();

            foreach (Customer customer in customerRepo.CustomerList)
            {
                if (customer.Name.Contains(customerSearch, StringComparison.OrdinalIgnoreCase)
                    || customer.PhoneNumber.Contains(customerSearch, StringComparison.OrdinalIgnoreCase))
                {
                    Customers.Add(customer);
                }
            }
        }

        public bool AllowSaving()
        {
            return !string.IsNullOrWhiteSpace(Make)
                && !string.IsNullOrWhiteSpace(Model)
                && Owner != null;
        }

        public void Save()
        {
            if (CanSave)
            {
                bicycleRepo.CreateBicycle(bicycle);
            }
        }
    }
}