using WPFVekto.Models;

namespace WPFVekto.ViewModels
{
    public class AddBicycleViewModel(CustomerRepository customerRepo, BicycleRepository BicycleRepository)
    {
        private CustomerRepository customerRepo = customerRepo;
        private BicycleRepository BicycleRepo = BicycleRepository;
       
        public Bicycle Bicycle { get; set; } = new();

        public bool CanSave { get; }

        public List<Customer> GetCustomerList()
        {
            return customerRepo.CustomerList;
        }

        public bool AllowSaving()
        {
            return (!string.IsNullOrWhiteSpace(Bicycle.Make)
                && !string.IsNullOrWhiteSpace(Bicycle.Model)
                && Bicycle.Owner != null);
        }

        public void Save()
        {
            if (CanSave)
            {
                BicycleRepo.CreateBicycle(Bicycle);
            }
        }

    }
}
