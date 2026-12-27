namespace parcels
{
    public class ShippingService
    {
        private IPriceCalculator _calculator;


        public ShippingService(IPriceCalculator calculator)
        {
            _calculator = calculator;
        }
        public decimal GetPrice(Parcel parcel)
        {
            return _calculator.Calculate(parcel);
        }
    }
}