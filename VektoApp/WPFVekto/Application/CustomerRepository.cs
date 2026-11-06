using VektoAppConsole.Domain;
namespace VektoAppConsole.Application
{
    public class CustomerRepository
    {
        public List<Customer> CustomerList { get; }

        public CustomerRepository()
        {
            CustomerList = new List<Customer>();
            CreateCustomer("Ben", "12 34 56 78");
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

        public List<Customer>? FindByPhoneNumber(string phoneNumber)
        {
            if (CustomerList.Count == 0)
            {
                return null;
            }

            List<Customer> matchingCustomers = new List<Customer>();

            foreach (Customer customer in CustomerList)
            {
                if (customer.PhoneNumber == phoneNumber)
                {
                    matchingCustomers.Add(customer);
                }
            }

            return matchingCustomers;
        }
    }
}
