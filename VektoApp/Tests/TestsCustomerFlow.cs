using WPFVekto.Models;
using WPFVekto.ViewModels;

namespace Tests
{
    [TestClass]
    public sealed class TestsCustomerFlow
    {
        [TestMethod]
        public void CreateValidCustomer()
        {
            CustomerRepository customerRepo = new();
            CustomerEditorViewModel viewModel = new(customerRepo);

            viewModel.Name = "Anna";
            viewModel.PhoneNumber = "12 34 56 78";
            bool saved = viewModel.Save();

            Assert.IsTrue(saved);
            Assert.HasCount(1, customerRepo.CustomerList);
            Assert.AreEqual("Anna", customerRepo.CustomerList[0].Name);
            Assert.AreEqual("12345678", customerRepo.CustomerList[0].PhoneNumber);
        }

        [TestMethod]
        [DataRow("1234abcd")]
        [DataRow("1234567")]
        [DataRow("123456789")]
        [DataRow("")]
        public void CreateInvalidCustomer(string phoneNumber)
        {
            CustomerRepository customerRepo = new();
            CustomerEditorViewModel viewModel = new(customerRepo);

            viewModel.Name = "Anna";
            viewModel.PhoneNumber = phoneNumber;
            bool saved = viewModel.Save();

            Assert.IsFalse(saved);
            Assert.IsEmpty(customerRepo.CustomerList);
            Assert.AreNotEqual("", viewModel.ValidationMessage);
        }

        [TestMethod]
        public void DuplicatePhoneNumberIsRejected()
        {
            CustomerRepository customerRepo = new();
            customerRepo.CreateCustomer("Bo", "12345678");
            CustomerEditorViewModel viewModel = new(customerRepo);

            viewModel.Name = "Anna";
            viewModel.PhoneNumber = "12 34 56 78";

            Assert.IsFalse(viewModel.CanSave);
            Assert.AreEqual("Telefonnummer er allerede i brug.", viewModel.ValidationMessage);
            Assert.HasCount(1, customerRepo.CustomerList);
        }

        [TestMethod]
        public void CanSaveBecomesTrueWithValidInput()
        {
            CustomerRepository customerRepo = new();
            CustomerEditorViewModel viewModel = new(customerRepo);

            viewModel.Name = "Anna";
            viewModel.PhoneNumber = "12 34 56 78";

            Assert.IsTrue(viewModel.CanSave);
            Assert.IsTrue(viewModel.SaveCustomerCommand.CanExecute(viewModel));
            Assert.AreEqual("", viewModel.ValidationMessage);
        }

        [TestMethod]
        public void SaveCommandSavesAndRaisesSaved()
        {
            CustomerRepository customerRepo = new();
            CustomerEditorViewModel viewModel = new(customerRepo);
            bool savedWasRaised = false;
            viewModel.Saved += () => savedWasRaised = true;
            viewModel.Name = "Anna";
            viewModel.PhoneNumber = "12345678";

            viewModel.SaveCustomerCommand.Execute(viewModel);

            Assert.HasCount(1, customerRepo.CustomerList);
            Assert.IsTrue(savedWasRaised);
        }

        [TestMethod]
        public void EditCustomerUpdatesCustomerAndRow()
        {
            CustomerRepository customerRepo = new();
            customerRepo.CreateCustomer("Anna", "12345678");
            ViewCustomersViewModel viewCustomers = new(customerRepo);
            CustomerItemViewModel row = viewCustomers.CustomerList.Customers[0];
            CustomerEditorViewModel editor = viewCustomers.CreateCustomerEditorViewModel(row);

            editor.Name = "Anna Hansen";
            editor.PhoneNumber = "12345678";
            bool saved = editor.Save();

            Assert.IsTrue(editor.IsEditing);
            Assert.IsTrue(saved);
            Assert.HasCount(1, customerRepo.CustomerList);
            Assert.AreEqual("Anna Hansen", customerRepo.CustomerList[0].Name);
            Assert.AreEqual("Anna Hansen", row.Name);
        }

        [TestMethod]
        public void DeleteSelectedCustomer()
        {
            CustomerRepository customerRepo = new();
            customerRepo.CreateCustomer("Anna", "12345678");
            customerRepo.CreateCustomer("Bo", "87654321");
            ViewCustomersViewModel viewCustomers = new(customerRepo);
            bool canDeleteWithoutSelection = viewCustomers.DeleteCustomerCommand.CanExecute(viewCustomers);

            viewCustomers.CustomerList.SelectedCustomer = viewCustomers.CustomerList.Customers[0];
            viewCustomers.DeleteCustomerCommand.Execute(viewCustomers);

            Assert.IsFalse(canDeleteWithoutSelection);
            Assert.HasCount(1, customerRepo.CustomerList);
            Assert.AreEqual("Bo", customerRepo.CustomerList[0].Name);
            Assert.HasCount(1, viewCustomers.CustomerList.Customers);
        }

        [TestMethod]
        public void AddCommandRequestsCreateEditor()
        {
            ViewCustomersViewModel viewCustomers = new(new CustomerRepository());
            CustomerEditorViewModel? requestedEditor = null;
            viewCustomers.CustomerEditorRequested += editor => requestedEditor = editor;

            viewCustomers.AddCustomerCommand.Execute(viewCustomers);

            Assert.IsNotNull(requestedEditor);
            Assert.IsFalse(requestedEditor.IsEditing);
        }

        [TestMethod]
        public void CustomerSearchFiltersList()
        {
            CustomerRepository customerRepo = new();
            customerRepo.CreateCustomer("Anna", "12345678");
            customerRepo.CreateCustomer("Bo", "87654321");
            ViewCustomersViewModel viewCustomers = new(customerRepo);

            viewCustomers.CustomerList.CustomerSearch = "ann";

            Assert.HasCount(1, viewCustomers.CustomerList.Customers);
            Assert.AreEqual("Anna", viewCustomers.CustomerList.Customers[0].Name);
        }
    }
}
