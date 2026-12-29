namespace parcels
{
    public class ReportService
    {
        private readonly ParcelManager _parcelManager;
        
        public ReportService (ParcelManager parcelManager)
        {
            _parcelManager = parcelManager;
        }
        public List<CityReport> GetCityReports()
        {
            return _parcelManager.GetAll()
                .GroupBy(p => p.City.Trim().ToLower())
                .Select(g => new CityReport(
                    g.First().City,
                    g.Count(),
                    g.Sum(p => p.Weight)
                ))
                .OrderByDescending(r => r.TotalWeight)
                .ToList();
        }

        public List<Parcel> GetHeaviest(int count)
        {
            return _parcelManager.GetAll()
                .OrderByDescending(p => p.Weight)
                .Take(count)
                .ToList();
        }

        public List<Parcel> GetWithoutCourier()
        {
            return _parcelManager.GetAll()
                .Where(p => p.Courier == null)
                .ToList();
        }

        public int CountByStatus(ParcelStatus status)
        {
            return _parcelManager.GetAll()
                .Count(p => p.Status == status);
        }

        public decimal GetTotalPrice(IPriceCalculator calculator)
        {
            return _parcelManager.GetAll()
                .Sum(p => calculator.Calculate(p));
        }
    }
}
    