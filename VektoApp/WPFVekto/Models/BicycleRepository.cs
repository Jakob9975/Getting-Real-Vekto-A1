using System.Collections.ObjectModel;

namespace WPFVekto.Models
{
    public class BicycleRepository
    {
        public ObservableCollection<Bicycle> BicycleList { get; }

        public BicycleRepository()
        {
            BicycleList = new();
        }

        public void CreateBicycle(Bicycle bicycle)
        {
            BicycleList.Add(bicycle);
        }

        public ObservableCollection<Bicycle> GetBicyclesByCustomer(Customer customer)
        {

            if (BicycleList.Count == 0) return null;

            ObservableCollection<Bicycle> matchingOwner = new();

            foreach (Bicycle bicycle in BicycleList)
            {
                if (bicycle.Owner == customer)
                {
                    matchingOwner.Add(bicycle);
                }
                
            }
            return matchingOwner;
        }
    }
}
