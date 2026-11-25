using System.Collections.ObjectModel;
using System.IO;

namespace WPFVekto.Models
{
    public class CustomerRepository : IPersistence
    {
        private int _customerCount = 0;

        public ObservableCollection<Customer> CustomerList { get; }

        public CustomerRepository()
        {
            CustomerList = new();
        }

        public void CreateCustomer(string name, string phoneNumber)
        {
            _customerCount += 1;
            CustomerList.Add(new Customer(_customerCount ,name, phoneNumber.Replace(" ", "")));
        }

        public void SaveToFile(string path)
        {
            using (StreamWriter writer = new StreamWriter(path))
            {
                foreach (Customer customer in CustomerList)
                {
                    writer.WriteLine($"{customer.Id};{customer.Name};{customer.PhoneNumber}");
                }
            }
        }

        public void LoadFromFile(string path)
        {
            CustomerList.Clear();
            _customerCount = 0;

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

                    if (id > _customerCount)
                    {
                        _customerCount = id;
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
    }
}
