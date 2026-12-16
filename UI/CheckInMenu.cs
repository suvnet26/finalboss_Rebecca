class CheckInMenu
{
    //Methods for checkin and -out
    private readonly BookingService _bookingService;

    public CheckInMenu(BookingService bookingService)
    {
        _bookingService = bookingService;
    }

    /*Method for select checkin or -out
   */
    public void CheckInOrOut()
    {
        while (true)
        {
            Console.Clear();
            Console.WriteLine("--- Checka in/ut ---");

            Console.WriteLine("1.Checka in   2.Checka ut  3.Tillbaka till huvudmenyn");
            string choice = ConsoleInputReader.ReadNonEmptyText("Välj: ");
            switch (choice)
            {
                case "1":

                    CheckIn();
                    return;

                case "2":

                    CheckOut();
                    return;

                case "3":

                    return;

                default:

                    Console.WriteLine("Ogiltigt val, försök igen.");
                    ConsoleInputReader.WaitForAnyKey();
                    break;
            }
        }
    }

    /// <summary>
    /// Checks in guest and assign room to booking, shows the roomnumbers to user
    /// </summary>
    private void CheckIn()
    {
        Console.Clear();
        Console.WriteLine("--- Checka in ---");

        //Call method to get list of all bookings with arrival today
        List<BookedRoom> todaysArrivals = _bookingService.GetArrivals();

        //Go back to menu if no booking is found
        if (todaysArrivals.Count == 0)
        {
            Console.WriteLine("Det finns inga bokningar att checka in idag");
            return;
        }

        Console.WriteLine("Gäster som ska checka in idag:");

        ShowBookings(todaysArrivals);

        //Select which one to check in and link bookingnumber to match bookingId
        int bookingNumber = ReadBookingNumber(todaysArrivals);

        List<BookedRoom> selectedRooms = todaysArrivals
            .Where(b => b.BookingId == bookingNumber)
            .ToList();

        try
        {
            List<string> roomNumbers = _bookingService.CheckInBooking(selectedRooms);
            Console.WriteLine($"Bokning {bookingNumber} är nu incheckad.");
            Console.WriteLine($"Rumsnummer: {string.Join(", ", roomNumbers)}");
        }
        catch (InvalidOperationException ex)
        {
            Console.WriteLine(ex.Message);
        }
    }

    private void CheckOut()
    {
        Console.Clear();
        Console.WriteLine("--- Checka ut ---");

        List<BookedRoom> checkedInRooms = _bookingService.GetCheckedInRooms();

        //Go back to menu if no booking is found
        if (checkedInRooms.Count == 0)
        {
            Console.WriteLine("Det finns inga incheckade bokningar.");
            return;
        }

        ShowBookings(checkedInRooms);
        int bookingNumber = ReadBookingNumber(checkedInRooms);

        _bookingService.CheckOutBooking(bookingNumber);
        Console.WriteLine($"Bokning {bookingNumber} är nu utcheckad.");
    }

    private void ShowBookings(List<BookedRoom> bookedRooms)
    {
        //GroupBy BookingId to create a clean list for user
        var bookings = bookedRooms.GroupBy(a => a.BookingId);

        foreach (var booking in bookings)
        {
            //Print out bookingId and name of customer
            Console.WriteLine(
                $"Bokning {booking.Key}: {booking.First().CustomerName}, "
                    + $"planerad avresa {booking.First().BookedCheckout:yyyy-MM-dd}"
            );

            //Then list all rooms linked to that bookingId
            foreach (BookedRoom room in booking)
            {
                string guestWord = room.GuestCount > 1 ? "gäster" : "gäst";
                Console.WriteLine($"    {room.StandardDescription}, {room.GuestCount} {guestWord}");
            }
        }
    }

    private int ReadBookingNumber(List<BookedRoom> bookedRooms)
    {
        int bookingNumber = ConsoleInputReader.ReadInt("Ange bokningsnummer: ");

        while (!bookedRooms.Any(b => b.BookingId == bookingNumber))
        {
            Console.WriteLine(
                $"{bookingNumber} går inte att hitta, se till att välja ett från listan."
            );
            bookingNumber = ConsoleInputReader.ReadInt("Ange bokningsnummer: ");
        }

        return bookingNumber;
    }
}
