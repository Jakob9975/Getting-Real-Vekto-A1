namespace WPFVekto.Models
{
    public class Customer
    {
        public int Id { get; }

        public string Name { get; private set; }
        public string PhoneNumber { get; private set; }

        public Customer(int id, string name, string phoneNumber)
        {
            Id = id;
            Name = name;
            PhoneNumber = phoneNumber;
        }

        public void UpdateDetails(string name, string phoneNumber)
        {
            Name = name;
            PhoneNumber = phoneNumber;
        }

        public override string ToString()
        {
            return $"{Name};{PhoneNumber}";
        }
    }
}
