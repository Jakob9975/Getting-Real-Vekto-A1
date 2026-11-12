using System;
using System.Collections.Generic;
using System.Text;

namespace WPFVekto.Models
{
    public class Bicycle
    {
        public string Make { get; set; }

        public string Model { get; set; }

        public Customer Owner { get; set; }

        public Bicycle(string make = null, string model = null, Customer owner = null)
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