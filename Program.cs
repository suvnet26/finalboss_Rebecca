class Program
{
    private static readonly RoomService _roomService = new RoomService();
    private static readonly BookingService _bookingService = new BookingService();

    public static void Main()
    {
        while (true)
        {
            Console.WriteLine("Välkommen till hotell Blåklockan!");
            Console.WriteLine("---------------------------------");
            Console.WriteLine("------------- MENY ------------");
            Console.WriteLine("1.Boka   2.Checka in/ut  3.Avboka    4.Recension");

            string choice = ConsoleInputReader.ReadNonEmptyText("Välj: ");
            switch (choice)
            {
                case "1":
                    //Boka
                    CreateBooking();
                    ConsoleInputReader.WaitForAnyKey();
                    break;

                case "2":
                    // Checka in/ut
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
            }
        }
    }

    private static void CreateBooking()
    {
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
            int selectRoom = ConsoleInputReader.ReadInt("Ange önskat rum: ");
            int choice = selectRoom - 1;
            if (choice >= availableStandards.Count || availableStandards[choice].FreeRooms == 0)
            {
                Console.WriteLine("Du måste välja ett ledigt rum från listan.");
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
        bool continueToBooking = ConsoleInputReader.ReadYesOrNo("Vill du gå vidare och boka?");
        if (!continueToBooking)
        {
            Console.WriteLine("Bokningen avbröts.");
            return;
        }
    }
}
