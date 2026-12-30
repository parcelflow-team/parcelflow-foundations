namespace parcels
{
    class Program
    {
        static void Main(string[] args)
        {
            ParcelManager manager = new ParcelManager();

            bool running = true;
            ReportService reportService = new ReportService(manager);
            while (running)
            {
                Console.WriteLine();
                Console.WriteLine("--- the Main Menu ---");
                Console.WriteLine("1. Add parcel");
                Console.WriteLine("2. List all parcels");
                Console.WriteLine("3. Search by city");
                Console.WriteLine("4. Remove parcel");
                Console.WriteLine("5. Weight bands");
                Console.WriteLine("6. Change status");
                Console.WriteLine("7. Show price");
                Console.WriteLine("8. Assign courier");
                Console.WriteLine("9. Reports");
                Console.WriteLine("0. Exit");
                Console.Write("Choose an option: ");

                string input = Console.ReadLine() ?? "";
                if (!int.TryParse(input, out int choice))
                {
                    Console.WriteLine("Invalid input. Please enter a number from 0 to 9.");
                    continue;
                }

                try
                {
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

                                if (!decimal.TryParse(weightText, out decimal weight))
                                {
                                    Console.WriteLine("Invalid weight number.");
                                }
                                else
                                {
                                    Parcel newParcel = new Parcel(tracking, city, weight);
                                    manager.Add(newParcel);
                                    Console.WriteLine("parcel added");
                                }
                            }
                            break;

                        case 2:
                            List<Parcel> allParcels = manager.GetAll();
                            if (allParcels.Count == 0)
                            {
                                Console.WriteLine("No parcels yet");
                            }
                            else
                            {
                                int index = 0;
                                foreach (Parcel p in allParcels)
                                {
                                    Console.WriteLine($"{index + 1}. {p}");
                                    index++;
                                }
                            }
                            break;

                        case 3:
                            Console.WriteLine("please enter the city name:");
                            string searchCity = Console.ReadLine() ?? "";

                            List<Parcel> found = manager.SearchByCity(searchCity);
                            if (found.Count == 0)
                            {
                                Console.WriteLine("no parcel found for this city");
                            }
                            else
                            {
                                decimal totalWeight = 0;
                                foreach (Parcel p in found)
                                {
                                    Console.WriteLine(p);
                                    totalWeight += p.Weight;
                                }
                                Console.WriteLine($"Count: {found.Count} | Total weight: {totalWeight:F2} kg");
                            }
                            break;

                        case 4:
                            Console.WriteLine("Enter tracking number to remove:");
                            string removeTracking = Console.ReadLine() ?? "";

                            bool removed = manager.Remove(removeTracking);
                            if (removed)
                            {
                                Console.WriteLine("Parcel removed");
                            }
                            else
                            {
                                Console.WriteLine("Parcel not found");
                            }
                            break;

                        case 5:
                            int[] bands = new int[3];
                            foreach (Parcel p in manager.GetAll())
                            {
                                if (p.Weight < 1)
                                {
                                    bands[0]++;
                                }
                                else if (p.Weight <= 5)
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

                        case 6:
                            Console.WriteLine("Enter tracking number:");
                            string trackToUpdate = Console.ReadLine() ?? "";
                            Parcel? targetParcel = manager.FindByTrackingNumber(trackToUpdate);

                            if (targetParcel == null)
                            {
                                Console.WriteLine("Parcel not found");
                            }
                            else
                            {
                                Console.WriteLine($"Current status: {targetParcel.Status}");
                                Console.WriteLine("Choose new status: Created, PickedUp, AtHub, OutForDelivery, Delivered, Failed");
                                string statusText = (Console.ReadLine() ?? "").Trim().ToLower();

                                ParcelStatus newStatus;
                                bool valid = true;

                                switch (statusText)
                                {
                                    case "created":
                                        newStatus = ParcelStatus.Created;
                                        break;
                                    case "pickedup":
                                        newStatus = ParcelStatus.PickedUp;
                                        break;
                                    case "athub":
                                        newStatus = ParcelStatus.AtHub;
                                        break;
                                    case "outfordelivery":
                                        newStatus = ParcelStatus.OutForDelivery;
                                        break;
                                    case "delivered":
                                        newStatus = ParcelStatus.Delivered;
                                        break;
                                    case "failed":
                                        newStatus = ParcelStatus.Failed;
                                        break;
                                    default:
                                        valid = false;
                                        newStatus = ParcelStatus.Created;
                                        break;
                                }

                                if (!valid)
                                {
                                    Console.WriteLine("Invalid status name. Please enter one status name only.");
                                }
                                else
                                {
                                    targetParcel.ChangeStatus(newStatus);
                                    Console.WriteLine($"Status updated to {targetParcel.Status}");
                                }
                            }
                            break;

                        case 7:
                            Console.WriteLine("Enter tracking number:");
                            string trackForPrice = Console.ReadLine() ?? "";
                            Parcel? priceParcel = manager.FindByTrackingNumber(trackForPrice);

                            if (priceParcel == null)
                            {
                                Console.WriteLine("Parcel not found");
                            }
                            else
                            {
                                Console.WriteLine("Choose shipping type (standard / express):");
                                string shippingType = (Console.ReadLine() ?? "").Trim().ToLower();

                                IPriceCalculator? calculator = null;
                                if (shippingType == "standard")
                                {
                                    calculator = new StandardPriceCalculator();
                                }
                                else if (shippingType == "express")
                                {
                                    calculator = new ExpressPriceCalculator();
                                }

                                if (calculator == null)
                                {
                                    Console.WriteLine("Invalid shipping type.");
                                }
                                else
                                {
                                    ShippingService service = new ShippingService(calculator);
                                    decimal price = service.GetPrice(priceParcel);
                                    Console.WriteLine($"Price ({shippingType}): {price:F2}");
                                }
                            }
                            break;

                        case 8:
                            Console.WriteLine("Enter tracking number:");
                            string trackForCourier = Console.ReadLine() ?? "";
                            Parcel? courierParcel = manager.FindByTrackingNumber(trackForCourier);

                            if (courierParcel == null)
                            {
                                Console.WriteLine("Parcel not found");
                            }
                            else
                            {
                                Console.Write("Enter courier name: ");
                                string name = Console.ReadLine() ?? "";

                                Console.Write("Enter courier phone: ");
                                string phone = Console.ReadLine() ?? "";

                                Console.Write("Enter courier plate: ");
                                string plate = Console.ReadLine() ?? "";

                                Courier courier = new Courier(name, phone, plate);
                                courierParcel.AssignCourier(courier);
                                Console.WriteLine($"Courier {courier.Name} assigned to {courierParcel.TrackingNumber}");
                            }
                            break;

                        case 9:
                            ShowReports(reportService);
                            static void ShowReports(ReportService reportService)
                            {
                                var cityReports = reportService.GetCityReports();
                                if (cityReports.Count == 0)
                                {
                                    Console.WriteLine("No parcels yet");
                                    return;
                                }

                                Console.WriteLine("\n--- 1. City Reports ---");
                                foreach (var report in cityReports)
                                {
                                    Console.WriteLine($"{report.City}: {report.Count} parcels, {report.TotalWeight} kg");
                                }

                                Console.WriteLine("\n--- 2. Top 3 Heaviest Parcels ---");
                                foreach (var parcel in reportService.GetHeaviest(3))
                                {
                                    Console.WriteLine($"{parcel.TrackingNumber} - {parcel.City} - {parcel.Weight} kg");
                                }

                                Console.WriteLine("\n--- 3. Parcels Without Courier ---");
                                var withoutCourier = reportService.GetWithoutCourier();
                                if (withoutCourier.Count == 0)
                                {
                                    Console.WriteLine("All parcels have a courier.");
                                }
                                else
                                {
                                    foreach (var parcel in withoutCourier)
                                    {
                                        Console.WriteLine($"{parcel.TrackingNumber} - {parcel.City}");
                                    }
                                }

                                Console.WriteLine("\n--- 4. Count By Status ---");
                                foreach (ParcelStatus status in Enum.GetValues<ParcelStatus>())
                                {
                                    Console.WriteLine($"{status}: {reportService.CountByStatus(status)}");
                                }

                                Console.WriteLine("\n--- 5. Total Price ---");
                                var standardTotal = reportService.GetTotalPrice(new StandardPriceCalculator());
                                var expressTotal = reportService.GetTotalPrice(new ExpressPriceCalculator());
                                Console.WriteLine($"Standard: {standardTotal}");
                                Console.WriteLine($"Express: {expressTotal}");
                            }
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
                catch (Exception error)
                {
                    Console.WriteLine($"Error: {error.Message}");
                }
            }
        }
    }
}