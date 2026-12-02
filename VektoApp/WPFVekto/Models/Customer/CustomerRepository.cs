using System.Collections.ObjectModel;
using System.IO;

namespace WPFVekto.Models
{
    public class CustomerRepository : IPersistence
    {
        private int _nextCustomerId = 1;

        public ObservableCollection<Customer> CustomerList { get; }

        public CustomerRepository()
        {
            CustomerList = new();
        }

        public void CreateCustomer(string name, string phoneNumber)
        {
            CustomerList.Add(new Customer(_nextCustomerId, name, CustomerValidator.NormalizePhoneNumber(phoneNumber)));
            _nextCustomerId += 1;
        }

        public void UpdateCustomer(Customer customer, string name, string phoneNumber)
        {
            customer.UpdateDetails(name, CustomerValidator.NormalizePhoneNumber(phoneNumber));
        }

        public void DeleteCustomer(Customer customer)
        {
            CustomerList.Remove(customer);
        }

        public void SaveToFile(string path)
        {
            // Write the complete data to a temporary file first.
            string tempPath = path + ".tmp";

            using (StreamWriter writer = new StreamWriter(tempPath))
            {
                foreach (Customer customer in CustomerList)
                {
                    writer.WriteLine($"{customer.Id};{customer.Name};{customer.PhoneNumber}");
                }
            }

            // Replace the original only after writing the temporary file succeeds.
            File.Move(tempPath, path, overwrite: true);
        }

        public void LoadFromFile(string path)
        {
            CustomerList.Clear();
            _nextCustomerId = 1;

            // The file may not exist the first time the program starts.
            if (!File.Exists(path))
            {
                return;
            }

            using (StreamReader reader = new StreamReader(path))
            {
                string? line;

                while((line = reader.ReadLine()) is not null)
                {
                    string[] fields = line.Split(';');

                    int id = int.Parse(fields[0]);
                    string name = fields[1];
                    string phoneNumber = fields[2];

                    CustomerList.Add(new Customer(id, name, phoneNumber));

                    if (id >= _nextCustomerId)
                    {
                        _nextCustomerId = id + 1;
                    }
                }
            }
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

        // This works like TryParse
        public bool GetCustomerById(int id, out Customer? result)
        {
            foreach (Customer customer in CustomerList)
            {
                if (customer.Id == id)
                {
                    result = customer;
                    return true;
                }
            }

            result = null;
            return false;
        }
    }
}
