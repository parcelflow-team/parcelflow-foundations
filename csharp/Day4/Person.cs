namespace parcels
{
    public abstract class Person
    {
        public string Name { get; }
        public string Phone { get; }
        public abstract string GetRole();
        public Person(string name, string phone) 
        {
            if(string.IsNullOrWhiteSpace(name))
            {
                throw new ArgumentException("Name cannot be empty");
            }
            if (string.IsNullOrWhiteSpace(phone) || phone.Length != 10 || !phone.StartsWith("05") || !long.TryParse(phone, out _))
            {
                throw new ArgumentException("phone number must be 10 digits starting with 05");
            }
            Name = name;
            Phone = phone;

        }
    }
}