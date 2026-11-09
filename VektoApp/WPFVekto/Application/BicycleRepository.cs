using System;
using System.Collections.Generic;
using System.Text;
using VektoAppConsole.Domain;

namespace WPFVekto.Application
{
    public class BicycleRepository
    {
        public List<Bicycle> BicycleList { get; }

        public BicycleRepository()
        {

        }

        public void CreateBicycle(string make, string model, Customer owner)
        {
            BicycleList.Add(new Bicycle(make, model, owner));
        }

        public List<Bicycle> GetBicyclesByCustomer(Customer customer)
        {
            if (Bicycle.owner == 0) return null;

            List<Bicyle> matchingOwner = new Bicycle();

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
