namespace WPFVekto.Models
{
    public class CustomerRepository
    {
        public List<Customer> CustomerList { get; }

        public CustomerRepository()
        {
            CustomerList = new List<Customer>();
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
            if (CustomerList.Count == 0)
            {
                return null;
            }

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
