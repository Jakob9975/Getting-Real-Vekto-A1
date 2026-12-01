using WPFVekto.Models;

namespace WPFVekto.ViewModels
{
    public class MainViewModel
    {
        public CustomerRepository CustomerRepo { get; }
        public BicycleRepository BicycleRepo { get; }

        public MainViewModel()
        {
            // Inttatnisate the repos we will use across the progralm
            CustomerRepo = new CustomerRepository();
            BicycleRepo = new BicycleRepository(CustomerRepo);

            // Fill reepos from files
            CustomerRepo.LoadFromFile("../../../Files/Customers.csv");
            BicycleRepo.LoadFromFile("../../../Files/Bicycles.csv");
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
