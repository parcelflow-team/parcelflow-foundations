namespace Parcels
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("How many parcels there are ? ");
            int parcel = Convert.ToInt32(Console.ReadLine());
            decimal total = 0;
            decimal heaviest = 0, lightest = 0;
            for (int i = 1; i <= parcel; i++)
            {
                Console.WriteLine("Enter weight for parcel " + i);
                decimal weight = Convert.ToDecimal(Console.ReadLine());
                total += weight;

                if (i ==1)
                { 
                    heaviest = weight;
                    lightest = weight;
                }
                else if (weight > heaviest)
                {
                    heaviest = weight;

                } else if (weight < lightest)
                {
                    lightest = weight;
                }
            }
            decimal average = total / parcel;
            Console.WriteLine("the average parcel:" + average.ToString("F2"));
            Console.WriteLine("the total parcel: " + total);
            Console.WriteLine("the heaviest parcel: " + heaviest);
            Console.WriteLine("the lightest parcel: " + lightest);
            Console.WriteLine("please Enter the city name: ");
            string city = Console.ReadLine();
            int days = GetDeliveryDays(city);
            Console.WriteLine("Delivery days:" + days);
        }

        static int GetDeliveryDays(string city)
        {
            switch (city)
            {
                case "Riyadh":
                    return 1;
                case "Jeddah":
                case " Dammam":
                    return 2;
                default:
                    return 4;
            }

        }

    }
}