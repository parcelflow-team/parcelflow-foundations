
namespace parcels
{
    class ParcelManager
    {
        private List<Parcel> parcels = new List<Parcel>();

        public Parcel? FindByTrackingNumber(string trackingNumber)
        {
            if (string.IsNullOrWhiteSpace(trackingNumber))
            {
                return null;
            }

            trackingNumber = trackingNumber.Trim().ToUpper();

            foreach (Parcel parcel in parcels)
            {
                if (parcel.TrackingNumber == trackingNumber)
                {
                    return parcel;
                }
            }

            return null;
        }

        public void Add(Parcel parcel)
        {
            if (FindByTrackingNumber(parcel.TrackingNumber) != null)
            {
                throw new InvalidOperationException($"Parcel with tracking number {parcel.TrackingNumber} already exists.");
            }

            parcels.Add(parcel);
        }

        public List<Parcel> GetAll()
        {
            return new List<Parcel>(parcels);
        }

        public List<Parcel> SearchByCity(string city)
        {
            List<Parcel> result = new List<Parcel>();

            if (string.IsNullOrWhiteSpace(city))
            {
                return result;
            }

            city = city.Trim().ToLower();

            foreach (Parcel parcel in parcels)
            {
                if (parcel.City.ToLower() == city)
                {
                    result.Add(parcel);
                }
            }

            return result;
        }

        public bool Remove(string trackingNumber)
        {
            Parcel? parcel = FindByTrackingNumber(trackingNumber);

            if (parcel == null)
            {
                return false;
            }

            parcels.Remove(parcel);
            return true;
        }
    }
}