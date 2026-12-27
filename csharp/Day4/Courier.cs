namespace parcels
{
    public class Courier : Person
    {
        public string VehiclePlate { get; }

        public Courier(string name, string phone, string vehiclePlate) : base(name, phone)
        {
            if (string.IsNullOrWhiteSpace(vehiclePlate))
            {
                throw new ArgumentException("Vehicle plate cannot be empty");
            }
            VehiclePlate = vehiclePlate;
        }

        public override string GetRole()
        {
            return "Courier";
        }
    }
}