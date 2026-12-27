namespace parcels
{
    public class Customer : Person
    {
        public string City { get; }
        public Customer(string name, string phone, string city) : base(name, phone)
        {
            if (string.IsNullOrWhiteSpace(city))
            {
                throw new ArgumentException("City cannot be empty");
            }
            City = city;
        }
        public override string GetRole()
        {
            return "Customer";
        }
    }
}