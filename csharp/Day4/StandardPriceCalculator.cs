
namespace parcels
{
     class StandardPriceCalculator : IPriceCalculator
    {
       public decimal Calculate(Parcel parcel)
        {
            decimal basePrice = 15m;

            if (parcel.Weight <= 5)
            {
                return basePrice;
            }
            else 
            {
                decimal extraWeight = parcel.Weight - 5;
                decimal extraKg = Math.Ceiling(extraWeight);
                return basePrice + (extraKg * 2m);
            }
           
        }
    }
}