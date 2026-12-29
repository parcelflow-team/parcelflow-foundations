
namespace parcels
{
   public class ParcelManager
    {
        private List<Parcel> parcels = new List<Parcel>();

        public Parcel? FindByTrackingNumber(string trackingNumber)
        {
            if (string.IsNullOrWhiteSpace(trackingNumber))
            {
                return null;
            }

            trackingNumber = trackingNumber.Trim().ToUpper();

            return parcels.FirstOrDefault(p => p.TrackingNumber == trackingNumber);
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
            
            if (string.IsNullOrWhiteSpace(city))
            {
                return new List<Parcel>();
            }

            city = city.Trim().ToLower();

            return parcels.Where(p => p.City.ToLower()== city).ToList();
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