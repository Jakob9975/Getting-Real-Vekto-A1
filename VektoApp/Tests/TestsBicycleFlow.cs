using WPFVekto.Models;
using WPFVekto.ViewModels;

namespace Tests
{
    [TestClass]
    public sealed class TestsBicycleFlow
    {
        [TestMethod]
        public void SaveValidBicycle()
        {
            // Arrange
            CustomerRepository customerRepo = new();
            customerRepo.CreateCustomer("Anna", "12345678");
            Customer owner = customerRepo.CustomerList[0];

            BicycleRepository bicycleRepo = new();
            EditBicycleViewModel viewModel = new(bicycleRepo, customerRepo);
            viewModel.Make = "Trek";
            viewModel.Model = "FX 3";
            viewModel.CustomerList.SelectedCustomer = viewModel.CustomerList.Customers[0];

            // Act
            bool result = viewModel.Save();

            // Assert
            Assert.IsTrue(result);
            Assert.HasCount(1, bicycleRepo.BicycleList);
            Bicycle saved = bicycleRepo.BicycleList[0];
            Assert.AreEqual("Trek", saved.Make);
            Assert.AreEqual("FX 3", saved.Model);
            Assert.AreSame(owner, saved.Owner);
        }

        [TestMethod]
        public void IncompleteBicycleIsNotSaved()
        {
            CustomerRepository customerRepo = new();
            customerRepo.CreateCustomer("Anna", "12345678");
            BicycleRepository bicycleRepo = new();
            EditBicycleViewModel viewModel = new(bicycleRepo, customerRepo);

            viewModel.Make = "Trek";
            viewModel.Model = "FX 3";
            bool saved = viewModel.Save();

            Assert.IsFalse(saved);
            Assert.IsFalse(viewModel.CanSave);
            Assert.IsFalse(viewModel.SaveBicycleCommand.CanExecute(viewModel));
            Assert.IsEmpty(bicycleRepo.BicycleList);
        }

        [TestMethod]
        public void CustomerSearchFiltersList()
        {
            CustomerRepository customerRepo = new();
            customerRepo.CreateCustomer("Anna", "12345678");
            customerRepo.CreateCustomer("Bo", "87654321");
            EditBicycleViewModel viewModel = new(new BicycleRepository(), customerRepo);

            viewModel.CustomerList.CustomerSearch = "ann";

            Assert.HasCount(1, viewModel.CustomerList.Customers);
            Assert.AreEqual("Anna", viewModel.CustomerList.Customers[0].Name);
        }

        [TestMethod]
        public void SavedBicycleAppearsInBicycleOverview()
        {
            MainViewModel mainViewModel = new();
            mainViewModel.CustomerRepo.CreateCustomer("Anna", "12345678");
            ViewBicyclesViewModel viewBicycles = mainViewModel.CreateViewBicyclesViewModel();
            EditBicycleViewModel editor = viewBicycles.CreateBicycleEditorViewModel();

            editor.Make = "Trek";
            editor.Model = "FX 3";
            editor.CustomerList.SelectedCustomer = editor.CustomerList.Customers[0];
            editor.Save();

            Assert.HasCount(1, viewBicycles.BicycleList.Bicycles);
            Assert.AreEqual("Trek", viewBicycles.BicycleList.Bicycles[0].Make);
            Assert.AreEqual("Anna", viewBicycles.BicycleList.Bicycles[0].OwnerName);
        }

        [TestMethod]
        public void EditBicycleUpdatesBicycleAndRow()
        {
            CustomerRepository customerRepo = new();
            customerRepo.CreateCustomer("Anna", "12345678");
            customerRepo.CreateCustomer("Bo", "87654321");
            BicycleRepository bicycleRepo = new();
            bicycleRepo.CreateBicycle(new Bicycle("Trek", "FX 3", customerRepo.CustomerList[0]));
            ViewBicyclesViewModel viewBicycles = new(bicycleRepo, customerRepo);
            BicycleItemViewModel row = viewBicycles.BicycleList.Bicycles[0];
            EditBicycleViewModel editor = viewBicycles.CreateBicycleEditorViewModel(row);
            bool canSaveAtStart = editor.CanSave;

            editor.Model = "FX 4";
            editor.CustomerList.SelectedCustomer = editor.CustomerList.Customers[1];
            bool saved = editor.Save();

            Assert.IsTrue(editor.IsEditing);
            Assert.IsTrue(canSaveAtStart);
            Assert.IsTrue(saved);
            Assert.HasCount(1, bicycleRepo.BicycleList);
            Assert.AreEqual("FX 4", bicycleRepo.BicycleList[0].Model);
            Assert.AreEqual("Bo", row.OwnerName);
        }

        [TestMethod]
        public void DeleteSelectedBicycle()
        {
            CustomerRepository customerRepo = new();
            BicycleRepository bicycleRepo = new();
            bicycleRepo.CreateBicycle(new Bicycle("Trek", "FX 3"));
            bicycleRepo.CreateBicycle(new Bicycle("Giant", "Escape"));
            ViewBicyclesViewModel viewBicycles = new(bicycleRepo, customerRepo);
            bool canDeleteWithoutSelection = viewBicycles.DeleteBicycleCommand.CanExecute(viewBicycles);

            viewBicycles.BicycleList.SelectedBicycle = viewBicycles.BicycleList.Bicycles[0];
            viewBicycles.DeleteBicycleCommand.Execute(viewBicycles);

            Assert.IsFalse(canDeleteWithoutSelection);
            Assert.HasCount(1, bicycleRepo.BicycleList);
            Assert.AreEqual("Giant", bicycleRepo.BicycleList[0].Make);
            Assert.HasCount(1, viewBicycles.BicycleList.Bicycles);
        }

        [TestMethod]
        public void EditCommandRequestsEditEditor()
        {
            BicycleRepository bicycleRepo = new();
            bicycleRepo.CreateBicycle(new Bicycle("Trek", "FX 3"));
            ViewBicyclesViewModel viewBicycles = new(bicycleRepo, new CustomerRepository());
            EditBicycleViewModel? requestedEditor = null;
            viewBicycles.BicycleEditorRequested += editor => requestedEditor = editor;
            viewBicycles.BicycleList.SelectedBicycle = viewBicycles.BicycleList.Bicycles[0];

            viewBicycles.EditBicycleCommand.Execute(viewBicycles);

            Assert.IsNotNull(requestedEditor);
            Assert.IsTrue(requestedEditor.IsEditing);
            Assert.AreEqual("Trek", requestedEditor.Make);
        }

        [TestMethod]
        public void BicycleSearchFiltersList()
        {
            CustomerRepository customerRepo = new();
            customerRepo.CreateCustomer("Anna", "12345678");
            BicycleRepository bicycleRepo = new();
            bicycleRepo.CreateBicycle(new Bicycle("Trek", "FX 3", customerRepo.CustomerList[0]));
            bicycleRepo.CreateBicycle(new Bicycle("Giant", "Escape"));
            ViewBicyclesViewModel viewBicycles = new(bicycleRepo, customerRepo);

            viewBicycles.BicycleList.BicycleSearch = "anna";

            Assert.HasCount(1, viewBicycles.BicycleList.Bicycles);
            Assert.AreEqual("Trek", viewBicycles.BicycleList.Bicycles[0].Make);
        }
    }
}
