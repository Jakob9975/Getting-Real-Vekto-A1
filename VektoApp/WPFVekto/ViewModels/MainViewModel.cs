using WPFVekto.Models;

namespace WPFVekto.ViewModels
{
    public class MainViewModel
    {
        public CustomerRepository CustomerRepo { get; }
        public BicycleRepository BicycleRepo { get; }

        private string _customersPath = "../../../Files/Customers.csv";
        private string _bicyclesPath = "../../../Files/Bicycles.csv";

        public MainViewModel()
        {
            // Inttatnisate the repos we will use across the progralm
            CustomerRepo = new CustomerRepository();
            BicycleRepo = new BicycleRepository(CustomerRepo);

            // Fill reepos from files
            CustomerRepo.LoadFromFile(_customersPath);
            BicycleRepo.LoadFromFile(_bicyclesPath);
        }

        public void SaveAll()
        {
            CustomerRepo.SaveToFile(_customersPath);
            BicycleRepo.SaveToFile(_bicyclesPath);
        }

        public ViewCustomersViewModel CreateViewCustomersViewModel()
        {
            return new ViewCustomersViewModel(CustomerRepo);
        }

        public ViewBicyclesViewModel CreateViewBicyclesViewModel()
        {
            return new ViewBicyclesViewModel(BicycleRepo, CustomerRepo);
        }
    }
}
