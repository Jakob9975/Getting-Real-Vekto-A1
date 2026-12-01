using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.IO;

namespace WPFVekto.Models
{
    public class BicycleRepository : IPersistence
    {
        public ObservableCollection<Bicycle> BicycleList { get; }

        private CustomerRepository? _customerRepo;

        public BicycleRepository(CustomerRepository? customerRepository = null)
        {
            BicycleList = new();
            _customerRepo = customerRepository;
        }

        public void CreateBicycle(Bicycle bicycle)
        {
            BicycleList.Add(bicycle);
        }

        public void UpdateBicycle(Bicycle bicycle, string make, string model, Customer? owner)
        {
            bicycle.UpdateDetails(make, model);
            bicycle.Owner = owner;
        }

        public void DeleteBicycle(Bicycle bicycle)
        {
            BicycleList.Remove(bicycle);
        }

        public List<Bicycle> FindBicycle(string search)
        {
            List<Bicycle> matchingBicycles = new List<Bicycle>();

            foreach (Bicycle bicycle in BicycleList)
            {
                bool matchesOwner = false;
                if (bicycle.Owner != null)
                {
                    matchesOwner = bicycle.Owner.Name.Contains(search, StringComparison.OrdinalIgnoreCase)
                        || bicycle.Owner.PhoneNumber.Contains(search, StringComparison.OrdinalIgnoreCase);
                }

                if (bicycle.Make.Contains(search, StringComparison.OrdinalIgnoreCase)
                    || bicycle.Model.Contains(search, StringComparison.OrdinalIgnoreCase)
                    || matchesOwner)
                {
                    matchingBicycles.Add(bicycle);
                }
            }

            return matchingBicycles;
        }

        public ObservableCollection<Bicycle> GetBicycleByCustomer(Customer customer)
        {
            ObservableCollection<Bicycle> matchingOwner = new();

            foreach (Bicycle bicycle in BicycleList)
            {
                if (bicycle.Owner == customer)
                {
                    matchingOwner.Add(bicycle);
                }
                
            }
            return matchingOwner;
        }

        public void SaveToFile(string path)
        {
            // Write the complete data to a temporary file first.
            string tempPath = path + ".tmp";

            using (StreamWriter writer = new StreamWriter(tempPath))
            {
                foreach (Bicycle bicycle in BicycleList)
                {
                    writer.WriteLine($"{bicycle.Id};{bicycle.Make};{bicycle.Model};{bicycle.Owner?.Id}");
                }
            }

            // Replace the original only after writing the temporary file succeeds.
            File.Move(tempPath, path, overwrite: true);

        }

        public void LoadFromFile(string path)
        {
            BicycleList.Clear();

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
                    string make = fields[1];
                    string model = fields[2];

                    // If a valid customer (owner) id is found, then check if a customer with matching id exits
                    if (_customerRepo != null 
                        && int.TryParse(fields[3], out int ownerId) 
                        && _customerRepo.GetCustomerById(ownerId, out Customer? owner))
                    {
                        // If we got here then we have: int ownerId, Customer owner
                        // Then the loaded bicycle can be created and added to the list as it won't be orphaned! Yay!
                        BicycleList.Add(new Bicycle(id, make, model, owner));
                    }
                    // We have an orphaned bicycle :(
                    // Then it's up to the user to fix (Perhaps we should tell them somehow)
                    else
                    {
                        BicycleList.Add(new Bicycle(id, make, model));
                    }
                }
            }
        }
    }
}
