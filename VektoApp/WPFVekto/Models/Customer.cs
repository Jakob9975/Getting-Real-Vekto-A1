namespace WPFVekto.Models
{
    public class Customer(string name, string phoneNumber)
    {
        public string Name { get; } = name;
        public string PhoneNumber { get; } = phoneNumber;
        

        public override string ToString()
        {
            return $"{Name};{PhoneNumber}";
        }
    }
}