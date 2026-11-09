namespace WPFVekto.Models
{
    public class BicycleRepository
    {
        public List<Bicycle> BicycleList { get; }

        public BicycleRepository()
        {
            BicycleList = new();
        }

        public void CreateBicycle(Bicycle bicycle)
        {
            BicycleList.Add(bicycle);
        }

        public List<Bicycle> GetBicyclesByCustomer(Customer customer)
        {

            if (BicycleList.Count == 0) return null;

            List<Bicycle> matchingOwner = new();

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
