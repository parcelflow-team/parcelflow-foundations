namespace parcels
{
    class Parcel
    {
        public string TrackingNumber { get; private set; }
        public string City { get; private set; }
        public decimal Weight { get; private set; }
        public ParcelStatus Status { get; private set; }

        public Parcel(string trackingNumber, string city, decimal weight)
        {
            if (string.IsNullOrWhiteSpace(trackingNumber))
            {
                throw new ArgumentException("the tracking number cannot be empty");
            }
            trackingNumber = trackingNumber.Trim().ToUpper();

            if (trackingNumber.Length != 13 || !trackingNumber.EndsWith("SA"))
            {
                throw new ArgumentException("Tracking number must be 13 characters and end with SA");
            }

            if (string.IsNullOrWhiteSpace(city))
            {
                throw new ArgumentException("the city cannot be empty");
            }
            city = city.Trim();

            if (weight <= 0)
            {
                throw new ArgumentException("the Weight must be more than 0");
            }
            TrackingNumber = trackingNumber;
            City = city;
            Weight = weight;
            Status = ParcelStatus.Created;

        }

        public override string ToString()
        {
            int days;
            switch (City.ToLower())
            {
                case "riyadh":
                    days = 1;
                    break;

                case "dammam":
                    days = 2;
                    break;

                case "amman":
                    days = 3;
                    break;

                default:
                    days = 4;
                    break;


            }
            string dayWord = days == 1 ? "day" : "days";
            return $"{TrackingNumber} | {City} | {Weight:F2} kg | {days} {dayWord} | {Status}";

        }

    }
}
