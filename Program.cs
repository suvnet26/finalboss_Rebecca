class Program
{
    private static readonly RoomService _roomService = new RoomService();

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
        int guests = ConsoleInputReader.ReadInt("Ange antalet gäster: ");
        int roomCount = ConsoleInputReader.ReadInt("Ange önskat antal rum: ");
        try
        {
            List<Room> rooms = _roomService.FindAvailableRooms(
                arrival,
                departure,
                guests,
                roomCount
            );
        }
        catch (ArgumentException ex)
        {
            Console.WriteLine(ex.Message);
        }
    }
}
