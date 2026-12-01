/*using WPFVekto.Models;
using WPFVekto.ViewModels;

namespace Tests
{
    [TestClass]
    public sealed class TestsCustomerFlow
    {
        // Try creating a valid customer from UI
        [TestMethod]
        public void CreateValidCustomer()
        {
            // Arrange
            CustomerRepository customerRepo = new();
            AddCustomerViewModel viewModel = new(customerRepo);

            // Act
            bool saved = viewModel.EnterCustomerDetails("Anna", "12 34 56 78");

            // Assert
            Assert.IsTrue(saved);
            Assert.HasCount(1, customerRepo.CustomerList);
            Assert.AreEqual("Anna", customerRepo.CustomerList[0].Name);
            Assert.AreEqual("12345678", customerRepo.CustomerList[0].PhoneNumber);
            Assert.AreEqual("Gemt!", viewModel.StatusFieldContent);
        }

        // Try creating an invalid customer from UI
        [TestMethod]
        [DataRow("1234abcd")]
        [DataRow("1234567")]
        [DataRow("123456789")]
        [DataRow("")]
        public void CreateInvalidCustomer(string phoneNumber)
        {
            // Arrange
            CustomerRepository customerRepo = new();
            AddCustomerViewModel viewModel = new(customerRepo);

            // Act
            bool saved = viewModel.EnterCustomerDetails("Anna", phoneNumber);

            // Assert
            Assert.IsFalse(saved);
            Assert.IsEmpty(customerRepo.CustomerList);
            Assert.AreEqual("Kunden kunne ikke gemmes.", viewModel.StatusFieldContent);
        }

        // A phone number that is already in use cannot be saved again
        [TestMethod]
        public void DuplicatePhoneNumberIsRejected()
        {
            // Arrange
            CustomerRepository customerRepo = new();
            customerRepo.CreateCustomer("Bo", "12345678");
            AddCustomerViewModel viewModel = new(customerRepo);

            // Act
            viewModel.TextBoxName = "Anna";
            viewModel.TextBoxPhone = "12 34 56 78";

            // Assert
            Assert.IsFalse(viewModel.CanSave);
            Assert.AreEqual("Telefonnummer er allerede i brug.", viewModel.StatusFieldPhoneContent);
            Assert.HasCount(1, customerRepo.CustomerList);
        }

        // Typing a valid name and phone number enables the save button
        [TestMethod]
        public void CanSaveBecomesTrueWithValidInput()
        {
            // Arrange
            CustomerRepository customerRepo = new();
            AddCustomerViewModel viewModel = new(customerRepo);

            // Act
            viewModel.TextBoxName = "Anna";
            viewModel.TextBoxPhone = "12 34 56 78";

            // Assert
            Assert.IsTrue(viewModel.CanSave);
            Assert.AreEqual("", viewModel.StatusFieldPhoneContent);
        }
    }
}
*/