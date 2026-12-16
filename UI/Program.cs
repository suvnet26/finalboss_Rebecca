class Program
{
    private static readonly RoomService _roomService = new RoomService(new RoomRepository());
    private static readonly BookingService _bookingService = new BookingService(
        new BookingRepository()
    );
    private static readonly CustomerService _customerService = new CustomerService();
    private static readonly CheckInMenu _checkInMenu = new CheckInMenu(_bookingService);
    private static readonly BookingMenu _bookingMenu = new BookingMenu(
        _bookingService,
        _roomService,
        _customerService
    );
    private static readonly ReviewService _reviewService = new ReviewService(
        new ReviewRepository()
    );
    private static readonly ReviewMenu _reviewMenu = new ReviewMenu(_reviewService);
    private static readonly RoomMenu _roomMenu = new RoomMenu(_roomService);

    public static void Main()
    {
        while (true)
        {
            Console.Clear();
            Console.WriteLine("Välkommen till hotell Blåklockan!");
            Console.WriteLine("---------------------------------");
            Console.WriteLine("------------- MENY ------------");
            Console.WriteLine("1.Boka   2.Checka in/ut  3.Avboka");
            Console.WriteLine("4.Recension  5.Brandlista  6.Hantera rum  7.Avsluta");
            string choice = ConsoleInputReader.ReadNonEmptyText("Välj: ");
            switch (choice)
            {
                case "1":
                    //Boka
                    _bookingMenu.CreateBooking();
                    ConsoleInputReader.WaitForAnyKey();
                    break;

                case "2":
                    _checkInMenu.CheckInOrOut();

                    ConsoleInputReader.WaitForAnyKey();
                    break;

                case "3":
                    _bookingMenu.CancelBooking();
                    ConsoleInputReader.WaitForAnyKey();
                    break;

                case "4":
                    _reviewMenu.ReadOrWriteReview();
                    ConsoleInputReader.WaitForAnyKey();
                    break;

                case "5":
                    _checkInMenu.ShowFireList();
                    ConsoleInputReader.WaitForAnyKey();
                    break;

                case "6":
                    _roomMenu.OpenOrCloseRoom();
                    ConsoleInputReader.WaitForAnyKey();
                    break;

                case "7":
                    Console.WriteLine("Hej då!");
                    return;

                default:
                    Console.WriteLine("Ogiltigt val, försök igen.");
                    ConsoleInputReader.WaitForAnyKey();
                    break;
            }
        }
    }
}
