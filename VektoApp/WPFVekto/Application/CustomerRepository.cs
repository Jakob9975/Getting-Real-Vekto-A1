using VektoAppConsole.Domain;
namespace VektoAppConsole.Application
{
    public class CustomerRepository
    {
        private List<Customer> customerList = new List<Customer>();

        public CustomerRepository()
        {
            CreateCustomer("Ben", "12 34 56 78");
        }

        public void CreateCustomer(string name, string phoneNumber)
        {
            customerList.Add(new Customer(name, phoneNumber.Replace(" ", "")));
        }

        public bool IsUsedPhoneNumber(string phoneNumber)
        {
            if (customerList.Count == 0)
            {
                return false;
            }

            foreach (Customer customer in customerList)
            {
                if (customer.PhoneNumber == phoneNumber)
                {
                    return true;
                }
            }

            return false;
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
