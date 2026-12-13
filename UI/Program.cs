class Program
{
    private static readonly RoomService _roomService = new RoomService(new RoomRepository());
    private static readonly BookingService _bookingService = new BookingService(
        new BookingRepository()
    );
    private static readonly CustomerService _customerService = new CustomerService();

    public static void Main()
    {
        while (true)
        {
            Console.Clear();
            Console.WriteLine("Välkommen till hotell Blåklockan!");
            Console.WriteLine("---------------------------------");
            Console.WriteLine("------------- MENY ------------");
            Console.WriteLine("1.Boka   2.Checka in/ut  3.Avboka");
            Console.WriteLine("4.Recension  5.Övrigt  6.Avsluta");
            string choice = ConsoleInputReader.ReadNonEmptyText("Välj: ");
            switch (choice)
            {
                case "1":
                    //Boka
                    CreateBooking();
                    ConsoleInputReader.WaitForAnyKey();
                    break;

                case "2":
                    CheckInOrOut();

                    ConsoleInputReader.WaitForAnyKey();
                    break;

                case "3":
                    //Avboka
                    ConsoleInputReader.WaitForAnyKey();
                    break;

                case "4":
                    //recension
                    ConsoleInputReader.WaitForAnyKey();
                    break;

                case "5":
                    //brandlista
                    ConsoleInputReader.WaitForAnyKey();
                    break;

                case "6":
                    Console.WriteLine("Hej då!");
                    return;

                default:
                    Console.WriteLine("Ogiltigt val, försök igen.");
                    break;
            }
        }
    }

    private static void CreateBooking()
    {
        Console.Clear();
        Console.WriteLine("--- Ny bokning ---");
        DateTime arrival = ConsoleInputReader.ReadDateTime("Skriv önskat datum för ankomst: ");
        DateTime departure = ConsoleInputReader.ReadDateTime("Skriv önskat datum för avresa: ");
        List<AvailableStandard> availableStandards; // Avaiting List from service
        try
        {
            availableStandards = _roomService.FindAvailableRooms(arrival, departure);
        }
        catch (ArgumentException ex)
        {
            Console.WriteLine(ex.Message);
            return;
        }
        List<ChosenRoom> chosenRooms = [];
        Console.WriteLine();
        Console.WriteLine("--- Lediga rum ---");
        while (true)
        {
            for (int i = 0; i < availableStandards.Count; i++)
            {
                Console.WriteLine(
                    $"{i + 1}. {availableStandards[i].Standard.Description} "
                        + $"{availableStandards[i].Standard.Beds} bäddar "
                        + $"{availableStandards[i].Standard.Price} kr/natt "
                        + $"{availableStandards[i].FreeRooms} lediga "
                );
            }
            Console.WriteLine();
            Console.WriteLine("--- Välj rum ---");
            int selectRoom = ConsoleInputReader.ReadInt("Rumsnummer: ");
            int choice = selectRoom - 1;
            if (choice >= availableStandards.Count || availableStandards[choice].FreeRooms == 0)
            {
                Console.WriteLine("Du måste välja ett ledigt rum från listan.");
                ConsoleInputReader.WaitForAnyKey();
                continue;
            }
            int guests = ConsoleInputReader.ReadInt("Ange antalet gäster i rummet: ");
            while (guests > availableStandards[choice].Standard.Beds)
            {
                Console.WriteLine(
                    $"Rummet kan inte ha mer än {availableStandards[choice].Standard.Beds} gäster."
                );
                guests = ConsoleInputReader.ReadInt("Ange antalet gäster i rummet: ");
            }
            chosenRooms.Add(
                new ChosenRoom
                {
                    Standard = availableStandards[choice].Standard,
                    GuestCount = guests,
                }
            );
            availableStandards[choice].FreeRooms--;
            bool addRoom = ConsoleInputReader.ReadYesOrNo("Vill du lägga till fler rum?");
            if (!addRoom)
                break;
        }
        Console.Clear();
        PrintConfirmation(chosenRooms, arrival, departure);
        bool continueToBooking = ConsoleInputReader.ReadYesOrNo("Vill du gå vidare och boka?");
        if (!continueToBooking)
        {
            Console.WriteLine("Bokningen avbröts.");
            return;
        }
        int customerId;
        string name;
        Console.WriteLine();
        Console.WriteLine("--- Kunduppgifter ---");
        while (true)
        {
            try
            {
                string phoneNumber = ConsoleInputReader.ReadNonEmptyText("Kundens telefonnummer: ");
                Customer? customer = _customerService.SearchCustomerToBooking(phoneNumber);
                if (customer != null)
                {
                    customerId = customer.Id;
                    name = customer.Name;
                    Console.WriteLine($"Kund hittad: {customer.Name}");
                    break;
                }
                else
                {
                    bool correctNumber = ConsoleInputReader.ReadYesOrNo(
                        $"Stämmer numret {phoneNumber}?"
                    );
                    if (!correctNumber)
                        continue;

                    Console.WriteLine("--- Lägg till ny kund ---");
                    name = ConsoleInputReader.ReadNonEmptyText("För och efternamn: ");
                    string? email = ConsoleInputReader.ReadOptionalText(
                        "Email (kan lämnas tomt): "
                    );

                    customerId = _customerService.CreateCustomer(name, phoneNumber, email);
                    break;
                }
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine(ex.Message);
                ConsoleInputReader.WaitForAnyKey();
            }
        }
        Console.Clear();
        int bookingId = _bookingService.CreateBooking(customerId, chosenRooms, arrival, departure);
        Console.WriteLine("---BOKNINGSBEKRÄFTELSE---");
        Console.WriteLine($"Bokningsnummer: {bookingId}");
        Console.WriteLine($"Gäst: {name}");
        PrintConfirmation(chosenRooms, arrival, departure);
        Console.WriteLine($"--- Tack för din bokning! ---");
    }

    private static void PrintConfirmation(
        List<ChosenRoom> chosenRooms,
        DateTime arrival,
        DateTime departure
    )
    {
        decimal totalPrice = _bookingService.CalculatePrice(chosenRooms, arrival, departure);
        Console.WriteLine($"{arrival:yyyy-MM-dd} - {departure:yyyy-MM-dd}");
        foreach (ChosenRoom room in chosenRooms)
        {
            string guestWord = room.GuestCount > 1 ? "gäster" : "gäst";
            Console.WriteLine(
                $"{room.Standard.Description} {room.GuestCount} {guestWord} "
                    + $"{room.Standard.Price} kr/natt."
            );
        }
        Console.WriteLine($"Totalpris: {totalPrice} kr");
    }

    private static void CheckInOrOut()
    {
        string choice = ConsoleInputReader.ReadNonEmptyText("1.Checka in.   2.Checka ut.");
        if (choice == "1")
        {
            CheckIn();
        }
    }

    private static void CheckIn()
    {
        List<TodaysArrival> todaysArrivals = _bookingService.GetArrivals();
        if (todaysArrivals.Count == 0)
        {
            Console.WriteLine("Det finns inga bokningar att checka in idag");
            return;
        }
        var bookings = todaysArrivals.GroupBy(a => a.BookingId);
        Console.WriteLine("Gäster som ska checka in idag:");
        foreach (var booking in bookings)
        {
            Console.WriteLine($"Bokning {booking.Key}: {booking.First().CustomerName}");
            foreach (TodaysArrival room in booking)
            {
                string guestWord = room.GuestCount > 1 ? "gäster" : "gäst";
                Console.WriteLine($"    {room.StandardDescription}, {room.GuestCount} {guestWord}");
            }
        }
    }
}
