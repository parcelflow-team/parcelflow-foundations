namespace parcels
{
    class Program
    {
        static void Main(string[] args)
        {
            List<string> trackingNumbers = new List<string>();
            List<string> cities = new List<string>();
            List<decimal> weights = new List<decimal>();

            bool running = true;
            while (running)
            {
                Console.WriteLine();
                Console.WriteLine("--- the Main Menu ---");
                Console.WriteLine("1. Add parcel");
                Console.WriteLine("2. List all parcels");
                Console.WriteLine("3. Search by city");
                Console.WriteLine("4. Remove parcel");
                Console.WriteLine("5. Weight bands");
                Console.WriteLine("0. Exit");
                Console.Write("Choose an option: ");

                string input = Console.ReadLine() ?? "";
                if (!int.TryParse(input, out int choice))
                {
                    Console.WriteLine("Invalid input. Please enter a number from 0 to 5.");
                    continue;
                }

                switch (choice)
                {
                    case 1:
                        Console.WriteLine("Enter parcel (tracking, city, weight) ---> RR123456789SA, Riyadh, 2.5:");
                        string parcel = Console.ReadLine() ?? "";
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
                            else if (city == "")
                            {
                                Console.WriteLine("city cannot be empty");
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
                                    Console.WriteLine("the weight should be greater than 0.");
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
                        break;

                    case 2:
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
                                string dayCount = days == 1 ? "day" : "days";
                                Console.WriteLine($"{index + 1}. {tracking} | {cities[index]} | {weights[index]:F2} kg | {days} {dayCount}");
                                index++;
                            }
                        }
                        break;

                    case 3:
                        Console.WriteLine("please enter the city name:");
                        string searchCity = Console.ReadLine() ?? "";
                        searchCity = searchCity.Trim();

                        int count = 0;
                        decimal totalWeight = 0;
                        for (int i = 0; i < cities.Count; i++)
                        {
                            if (cities[i].ToLower() == searchCity.ToLower())
                            {
                                int days = GetDeliveryDays(cities[i]);
                                string dayCount = days == 1 ? "day" : "days";
                                Console.WriteLine($"{trackingNumbers[i]} | {cities[i]} | {weights[i]:F2} kg | {days} {dayCount}");
                                count++;
                                totalWeight += weights[i];
                            }
                        }

                        if (count == 0)
                        {
                            Console.WriteLine("no parcel found for this city");
                        }
                        else
                        {
                            Console.WriteLine($"Count: {count} | Total weight: {totalWeight:F2} kg");
                        }
                        break;

                    case 4:
                        Console.WriteLine("Enter tracking number to remove:");
                        string removeTracking = Console.ReadLine() ?? "";
                        removeTracking = removeTracking.Trim();

                        int foundIndex = -1;

                        for (int i = 0; i < trackingNumbers.Count; i++)
                        {
                            if (trackingNumbers[i].ToLower() == removeTracking.ToLower())
                            {
                                foundIndex = i;
                                break;
                            }
                        }

                        if (foundIndex == -1)
                        {
                            Console.WriteLine("Parcel not found");
                        }
                        else
                        {
                            trackingNumbers.RemoveAt(foundIndex);
                            cities.RemoveAt(foundIndex);
                            weights.RemoveAt(foundIndex);
                            Console.WriteLine("Parcel removed");
                        }
                        break;

                    case 5:
                        int[] bands = new int[3];
                        foreach (decimal weight in weights)
                        {
                            if (weight < 1)
                            {
                                bands[0]++;
                            }
                            else if (weight <= 5)
                            {
                                bands[1]++;
                            }
                            else
                            {
                                bands[2]++;
                            }
                        }
                        Console.WriteLine($"Under 1 kg: {bands[0]}");
                        Console.WriteLine($"1 to 5 kg: {bands[1]}");
                        Console.WriteLine($"Over 5 kg: {bands[2]}");
                        break;

                    case 0:
                        running = false;
                        Console.WriteLine("Goodbye!");
                        break;

                    default:
                        Console.WriteLine("please choose number only from the menu");
                        break;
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
    }
}