namespace Parcels
{
    class Program
    {
        static void Main(string[] args)
        {
            bool isRunning = true;

            while (isRunning)
            {
                Console.WriteLine("\n--- The Main Menu ---");
                Console.WriteLine("1-Parcel weight stats");
                Console.WriteLine("2-Delivery days");
                Console.WriteLine("3-Tracking number validation");
                Console.WriteLine("0-Exit");

                if (int.TryParse(Console.ReadLine(), out var value))
                {
                    switch (value)
                    {
                        case 1:
                            Console.WriteLine("How many parcels there are ? ");
                            int parcel = Convert.ToInt32(Console.ReadLine());
                            decimal total = 0;
                            decimal heaviest = 0, lightest = 0;
                            for (int i = 1; i <= parcel; i++)
                            {
                                Console.WriteLine("Enter weight for parcel " + i);
                                decimal weight = Convert.ToDecimal(Console.ReadLine());
                                total += weight;

                                if (i == 1)
                                {
                                    heaviest = weight;
                                    lightest = weight;
                                }
                                else if (weight > heaviest)
                                {
                                    heaviest = weight;
                                }
                                else if (weight < lightest)
                                {
                                    lightest = weight;
                                }
                            }

                            decimal average = total / parcel;
                            Console.WriteLine("the average parcel:" + average.ToString("F2"));
                            Console.WriteLine("the total parcel: " + total);
                            Console.WriteLine("the heaviest parcel: " + heaviest);
                            Console.WriteLine("the lightest parcel: " + lightest);
                            break;

                        case 2:
                            Console.WriteLine("please Enter the city name: ");
                            string city = Console.ReadLine();
                            int days = GetDeliveryDays(city);
                            Console.WriteLine("Delivery days:" + days);
                            break;

                        case 3:
                            Console.WriteLine("the Tracking Number: ");
                            string tracking = Console.ReadLine();
                            bool isValid = IsValidTrackingNumber(tracking);
                            Console.WriteLine("Valid tracking number: " + isValid);
                            break;

                        case 0:

                            isRunning = false;
                            break;

                        default:
                            Console.WriteLine("please choose the right number from the menu");
                            break;
                    }
                }
                else
                {
                    Console.WriteLine("Invalid input, please enter a number.");
                }
            }
        }

        static int GetDeliveryDays(string city)
        {
            switch (city)
            {
                case "Riyadh":
                    return 1;
                case "Jeddah":
                case "Dammam":
                    return 2;
                default:
                    return 4;
            }
        }

        static bool IsValidTrackingNumber(string number)
        {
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
                else if (i < 11 && !char.IsDigit(number[i]))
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
    }
}