namespace parcels
{
  class Program
    {
        static void Main (string[] args)
        {
          List <string> trackingNumbers = new List<string> ();
          List <string> cities = new List<string> ();
          List <decimal> weights = new List<decimal> ();

            Console.WriteLine("Enter parcel (tracking, city, weight) ---> RR123456789SA, Riyadh, 2.5:");
            string parcel = Console.ReadLine () ??"";
            string[] parts = parcel.Split(',');

            if (parts.Length != 3)
            {
                Console.WriteLine("Reject form, please enter exactly 3 parts.");
            }
            else
            {
                string tracking = parts[0].Trim();
                string city = parts[1].Trim();
                string weightText = parts[2].Trim();

                if (!IsValidTrackingNumber(tracking))
                {
                    Console.WriteLine("invalid tracking number");
                }
                else
                {
                    bool exists = false;
                    for (int i = 0; i < trackingNumbers.Count; i++)
                    {
                        if (trackingNumbers[i].ToLower() == tracking.ToLower())
                        {
                            exists = true;
                            break;
                        }
                    }

                    if (exists)
                    {
                        Console.WriteLine("tracking number already exists");
                    }
                    else if (!decimal.TryParse(weightText, out decimal weight) || weight <= 0)
                    {
                        Console.WriteLine("the weight should be greater then 0.");
                    }
                    else
                    {
                        trackingNumbers.Add(tracking);
                        cities.Add(city);
                        weights.Add(weight);
                        Console.WriteLine("parcel added");
                    }

                }
            }

            if (trackingNumbers.Count == 0)
            {
                Console.WriteLine("No parcels yet");
            }
            else
            {
                int index = 0;
                foreach (string tracking in trackingNumbers)
                {
                    int days = GetDeliveryDays(cities[index]);
                    Console.WriteLine($"{index + 1}. {tracking} | {cities[index]} | {weights[index]:F2} kg | {days} day");
                    index++;
                }
            }
        }
        static int GetDeliveryDays(string city)
        {
            switch (city.ToLower())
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
    }

}