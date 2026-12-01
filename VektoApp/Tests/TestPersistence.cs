using System.IO;
using WPFVekto.Models;

namespace Tests
{
    [TestClass]
    public sealed class TestPersistence
    {
        [TestMethod]
        public void CustomerRepository_SavesAndLoadsCustomers()
        {
            string directory = CreateTempDirectory();
            try
            {
                string path = Path.Combine(directory, "customers.txt");
                CustomerRepository repository = new();
                repository.CreateCustomer("Anna", "12 34 56 78");
                repository.CreateCustomer("Bo", "87654321");
                repository.SaveToFile(path);

                CustomerRepository loaded = new();
                loaded.LoadFromFile(path);

                Assert.HasCount(2, loaded.CustomerList);
                Assert.AreEqual(1, loaded.CustomerList[0].Id);
                Assert.AreEqual("Anna", loaded.CustomerList[0].Name);
                Assert.AreEqual("12345678", loaded.CustomerList[0].PhoneNumber);
                Assert.AreEqual(2, loaded.CustomerList[1].Id);
                Assert.AreEqual("Bo", loaded.CustomerList[1].Name);

                loaded.CreateCustomer("Clara", "11112222");
                Assert.AreEqual(3, loaded.CustomerList[2].Id);
            }
            finally
            {
                Directory.Delete(directory, recursive: true);
            }
        }

        [TestMethod]
        public void BicycleRepository_SavesAndLoadsBicycles()
        {
            string directory = CreateTempDirectory();
            try
            {
                string path = Path.Combine(directory, "bicycles.txt");
                BicycleRepository repository = new();
                repository.CreateBicycle(new Bicycle(17, "Trek", "FX 3"));
                repository.CreateBicycle(new Bicycle(42, "Giant", "Escape"));
                repository.SaveToFile(path);

                BicycleRepository loaded = new();
                loaded.LoadFromFile(path);

                Assert.HasCount(2, loaded.BicycleList);
                Assert.AreEqual(17, loaded.BicycleList[0].Id);
                Assert.AreEqual("Trek", loaded.BicycleList[0].Make);
                Assert.AreEqual("FX 3", loaded.BicycleList[0].Model);
                Assert.AreEqual(42, loaded.BicycleList[1].Id);
                Assert.AreEqual("Giant", loaded.BicycleList[1].Make);
                Assert.AreEqual("Escape", loaded.BicycleList[1].Model);
            }
            finally
            {
                Directory.Delete(directory, recursive: true);
            }
        }

        private static string CreateTempDirectory()
        {
            string directory = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(directory);
            return directory;
        }
    }
}
