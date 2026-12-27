namespace parcels
{
   public class ExpressPriceCalculator: IPriceCalculator
    {
        public decimal Calculate(Parcel parcel)
        {
            StandardPriceCalculator standard = new StandardPriceCalculator();
            return standard.Calculate(parcel) + 20m;
        }
    }
}