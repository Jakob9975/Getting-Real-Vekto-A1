using WPFVekto.Models;

namespace WPFVekto.ViewModels
{
    public class MainViewModel
    {
        public CustomerRepository CustomerRepo { get; }
        public BicycleRepository BicycleRepo { get; }

        public MainViewModel()
        {
            CustomerRepo = new CustomerRepository();
            BicycleRepo = new BicycleRepository();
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
