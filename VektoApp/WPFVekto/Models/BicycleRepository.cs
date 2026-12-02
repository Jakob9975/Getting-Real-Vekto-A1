using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.IO;

namespace WPFVekto.Models
{
    public class BicycleRepository : IPersistence
    {
        // følgende burde være private, men er public lige nu, pga manglende lagdeling
        public int _nextBicycleId = 1;
        public ObservableCollection<Bicycle> BicycleList { get; }

        public BicycleRepository()
        {
            BicycleList = new();
        }

        public void CreateBicycle(Bicycle bicycle)
        {
            BicycleList.Add(bicycle);
        }

        public ObservableCollection<Bicycle> GetBicyclesByCustomer(Customer customer)
        {

            if (BicycleList.Count == 0) return null;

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
                foreach (Bicycle bicyle in BicycleList)
                {
                    writer.WriteLine($"{bicyle.Id};{bicyle.Make};{bicyle.Model}");
                }
            }

            // Replace the original only after writing the temporary file succeeds.
            File.Move(tempPath, path, overwrite: true);

        }

        public void LoadFromFile(string path)
        {
            BicycleList.Clear();
            _nextBicycleId = 1;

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

                    BicycleList.Add(new Bicycle(id, make, model));

                    if (id >= _nextBicycleId)
                    {
                        _nextBicycleId = id + 1;
                    }
                }
            }

        }
    }
}
