namespace WPFVekto.Models
{
    public class Customer
    {
        public int Id { get; }
        public string Name { get; }
        public string PhoneNumber { get; }

        public Customer(int id, string name, string phoneNumber)
        {
            Id = id;
            Name = name;
            PhoneNumber = phoneNumber;
        }
        
        public override string ToString()
        {
            return $"{Name};{PhoneNumber}";
        }
    }
}