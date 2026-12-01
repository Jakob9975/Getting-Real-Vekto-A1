using WPFVekto.Models;

namespace WPFVekto.ViewModels
{
    public class CustomerItemViewModel : ViewModelBase
    {
        private Customer _customer;

        public string Name
        {
            get { return _customer.Name; }
        }

        public string PhoneNumber
        {
            get { return _customer.PhoneNumber; }
        }

        public Customer Customer
        {
            get { return _customer; }
        }

        public CustomerItemViewModel(Customer customer)
        {
            _customer = customer;
        }

        public void Refresh()
        {
            OnPropertyChanged(nameof(Name));
            OnPropertyChanged(nameof(PhoneNumber));
        }
    }
}
