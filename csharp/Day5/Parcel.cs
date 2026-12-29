namespace parcels
{
   public class Parcel
    {
        public string TrackingNumber { get; private set; }
        public string City { get; private set; }
        public decimal Weight { get; private set; }
        public ParcelStatus Status { get; private set; }
        public Courier? Courier { get; private set; }

        private static bool IsValidTrackingNumber(string number)
        {
            number = number.ToUpper();
            if (number.Length != 13)
            {
                return false;
            }
            for (int i = 0; i < 13; i++)
            {
                if (i < 2 && !char.IsLetter(number[i]))
                {
                    return false;
                }
                else if (i >= 2 && i < 11 && !char.IsDigit(number[i]))
                {
                    return false;
                }
                else if (i == 11 && number[i] != 'S')
                {
                    return false;
                }
                else if (i == 12 && number[i] != 'A')
                {
                    return false;
                }
            }
            return true;
        }

        public Parcel(string trackingNumber, string city, decimal weight)
        {
            if (string.IsNullOrWhiteSpace(trackingNumber))
            {
                throw new ArgumentException("the tracking number cannot be empty");
            }
            trackingNumber = trackingNumber.Trim().ToUpper();

            if (!IsValidTrackingNumber(trackingNumber))
            {
                throw new ArgumentException("Invalid tracking number. Must be 2 letters, 9 digits, then SA.");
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

        public int GetDeliveryDays()
        {
            switch (City.ToLower())
            {
                case "riyadh":
                    return 1;
                case "jeddah":
                case "dammam":
                    return 2;
                default:
                    return 4;
            }
        }

        public override string ToString()
        {
            int days = GetDeliveryDays();
            string dayWord = days == 1 ? "day" : "days";
            string courierText = Courier == null ? "no courier" : Courier.Name;
            return $"{TrackingNumber} | {City} | {Weight:F2} kg | {days} {dayWord} | {Status} | {courierText}";
        }

        public void ChangeStatus(ParcelStatus newStatus)
        {
            if (Status == ParcelStatus.Created && newStatus == ParcelStatus.PickedUp && Courier == null)
            {
                throw new InvalidOperationException("Parcel needs a courier first.");
            }

            bool isAllowed = false;
            switch (Status)
            {
                case ParcelStatus.Created:
                    isAllowed = newStatus == ParcelStatus.PickedUp && Courier != null;
                    break;

                case ParcelStatus.PickedUp:
                    isAllowed = newStatus == ParcelStatus.AtHub;
                    break;

                case ParcelStatus.AtHub:
                    isAllowed = newStatus == ParcelStatus.OutForDelivery;
                    break;

                case ParcelStatus.OutForDelivery:
                    isAllowed = newStatus == ParcelStatus.Delivered || newStatus == ParcelStatus.Failed;
                    break;

                case ParcelStatus.Failed:
                    isAllowed = newStatus == ParcelStatus.AtHub;
                    break;

                case ParcelStatus.Delivered:
                    isAllowed = false;
                    break;
            }
            if (!isAllowed)
            {
                throw new InvalidOperationException($"Cannot change status from {Status} to {newStatus}.");
            }
            else
            {
                Status = newStatus;
            }
        }
        public void AssignCourier(Courier courier)
        {
            if (Status != ParcelStatus.Created)
            {
                throw new InvalidOperationException("Cannot assign courier unless parcel status is Created");
            }
            Courier = courier;
        }
    }
}