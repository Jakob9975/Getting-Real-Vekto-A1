/*using WPFVekto.Models;
using WPFVekto.ViewModels;

namespace Tests
{
    [TestClass]
    public sealed class TestsBicycleFlow
    {
        // Saving a bicycle with make, model and owner adds it to the repository
        [TestMethod]
        public void SaveValidBicycle()
        {
            // Arrange
            CustomerRepository customerRepo = new();
            customerRepo.CreateCustomer("Anna", "12345678");
            Customer owner = customerRepo.CustomerList[0];
            BicycleRepository bicycleRepo = new();
            AddBicycleViewModel viewModel = new(customerRepo, bicycleRepo);

            // Act
            viewModel.Make = "Trek";
            viewModel.Model = "FX 3";
            viewModel.SelectedCustomer = owner;
            viewModel.Save();

            // Assert
            Assert.HasCount(1, bicycleRepo.BicycleList);
            Bicycle saved = bicycleRepo.BicycleList[0];
            Assert.AreEqual("Trek", saved.Make);
            Assert.AreEqual("FX 3", saved.Model);
            Assert.AreSame(owner, saved.Owner);
        }

        // A bicycle without an owner cannot be saved
        [TestMethod]
        public void IncompleteBicycleIsNotSaved()
        {
            // Arrange
            CustomerRepository customerRepo = new();
            customerRepo.CreateCustomer("Anna", "12345678");
            BicycleRepository bicycleRepo = new();
            AddBicycleViewModel viewModel = new(customerRepo, bicycleRepo);

            // Act
            viewModel.Make = "Trek";
            viewModel.Model = "FX 3";
            viewModel.Save();

            // Assert
            Assert.IsFalse(viewModel.CanSave);
            Assert.IsEmpty(bicycleRepo.BicycleList);
        }

        // Typing in the search box filters the customer list by name
        [TestMethod]
        public void CustomerSearchFiltersList()
        {
            // Arrange
            CustomerRepository customerRepo = new();
            customerRepo.CreateCustomer("Anna", "12345678");
            customerRepo.CreateCustomer("Bo", "87654321");
            AddBicycleViewModel viewModel = new(customerRepo, new BicycleRepository());

            // Act
            viewModel.CustomerSearch = "ann";

            // Assert
            Assert.HasCount(1, viewModel.Customers);
            Assert.AreEqual("Anna", viewModel.Customers[0].Name);
        }

        // A bicycle saved from the Add window shows up in the main window's list
        [TestMethod]
        public void SavedBicycleAppearsInMainView()
        {
            // Arrange
            MainViewModel mainViewModel = new();
            mainViewModel.CustomerRepo.CreateCustomer("Anna", "12345678");
            AddBicycleViewModel viewModel = new(mainViewModel.CustomerRepo, mainViewModel.BicycleRepo);

            // Act
            viewModel.Make = "Trek";
            viewModel.Model = "FX 3";
            viewModel.SelectedCustomer = viewModel.Customers[0];
            viewModel.Save();

            // Assert
            Assert.HasCount(1, mainViewModel.Bicycles);
            Assert.AreEqual("Trek", mainViewModel.Bicycles[0].Make);
        }
    }
}
*/