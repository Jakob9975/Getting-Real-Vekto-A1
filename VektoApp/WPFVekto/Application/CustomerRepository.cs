using VektoAppConsole.Domain;
namespace VektoAppConsole.Application
{
    public class CustomerRepository
    {
        private List<Customer> customerList = new List<Customer>();

        public void CreateCustomer(string name, string phoneNumber)
        {
            customerList.Add(new Customer(name, phoneNumber));
        }

        public List<Customer>? FindByPhoneNumber(string phoneNumber)
        {
            if (customerList.Count == 0)
            {
                return null;
            }

            List<Customer> matchingCustomers = new List<Customer>();

            foreach (Customer customer in customerList)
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
