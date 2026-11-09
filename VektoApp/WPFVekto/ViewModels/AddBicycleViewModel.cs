

using System.Xml.Linq;
using VektoAppConsole.Application;
using VektoAppConsole.Domain;

namespace WPFVekto.ViewModels
{
    public class AddBicycleViewModel(CustomerRepository customerRepo, BicycleRepository bicycleRepository)
    {
        private CustomerRepository customerRepo = customerRepo;
        private BicycleRepository bicyleRepo = bicycleRepository;

        public string Make { get; set; }
        public string Model { get; set; }
        public Customer Owner { get; set; }
        public bool CanSave { get; }

        public List<Customer> GetCustomerList()
        {
            return customerRepo.CustomerList;
        }

        public bool AllowSaving()
        {
            return (!string.IsNullOrWhiteSpace(Make)
                && !string.IsNullOrWhiteSpace(Model)
                && Owner != null);
        }

        public void Save()
        {
            if (CanSave)
            {
                bicyleRepo.CreateBicyle(Make, Model, Owner);
            }
        }

    }
}
