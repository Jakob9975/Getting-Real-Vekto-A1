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