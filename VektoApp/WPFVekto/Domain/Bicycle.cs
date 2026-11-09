using System;
using System.Collections.Generic;
using System.Text;
using VektoAppConsole.Domain;

namespace WPFVekto
{
    public class Bicycle
    {
        public string Make { get; }
        public string Model { get; }
        public Customer Owner { get; }
        
        public Bicycle(string make, string model, Customer owner)
        {
            Make = make;
            Model = model;
            Owner = owner;
        }

        public override string ToString()
        {
            return $"Make: {Make} Model: {Model} Owner {Owner}";
        }



    }
}
