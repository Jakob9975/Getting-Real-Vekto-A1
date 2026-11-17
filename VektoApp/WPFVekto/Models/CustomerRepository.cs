using System.Collections.ObjectModel;

namespace WPFVekto.Models
{
    public class CustomerRepository
    {
        public ObservableCollection<Customer> CustomerList { get; }

        public CustomerRepository()
        {
            CustomerList = new();
        }

        public void CreateCustomer(string name, string phoneNumber)
        {
            CustomerList.Add(new Customer(name, phoneNumber.Replace(" ", "")));
        }

        public bool PhoneNumberExists(string phoneNumber)
        {

            if (CustomerList.Count == 0) return false;

            foreach (Customer customer in CustomerList)
            {
                if (customer.PhoneNumber == phoneNumber) return true;
            }

            return false;
        }

        public List<Customer> FindCustomer(string search)
        {
            List<Customer> matchingCustomers = new List<Customer>();

            foreach (Customer customer in CustomerList)
            {
                if (customer.Name.Contains(search, StringComparison.OrdinalIgnoreCase)
                    || customer.PhoneNumber.Contains(search, StringComparison.OrdinalIgnoreCase))
                {
                    matchingCustomers.Add(customer);
                }
            }

            return matchingCustomers;
        }
    }
}
