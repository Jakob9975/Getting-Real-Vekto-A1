namespace WPFVekto.Models
{
    public class Bicycle
    {
        private static int _nextId = 1;

        public int Id { get; }
        public string Make { get; set; }
        public string Model { get; set; }

        public Customer? Owner { get; set; }

        public Bicycle(string make, string model, Customer? owner = null)
            : this(_nextId, make, model, owner)
        {
        }

        public Bicycle(int id, string make, string model, Customer? owner = null)
        {
            Id = id;
            Make = make;
            Model = model;
            Owner = owner;

            if (id >= _nextId)
            {
                _nextId = id + 1;
            }
        }

        public void UpdateDetails(string make, string model)
        {
            Make = make;
            Model = model;
        }

        public override string ToString()
        {
            return $"Make: {Make} Model: {Model} Owner {Owner}";
        }
    }
}
