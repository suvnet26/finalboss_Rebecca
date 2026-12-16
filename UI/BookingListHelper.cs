public static class BookingListHelper
{
    public static void ShowBookings(List<BookedRoom> bookedRooms)
    {
        //GroupBy BookingId to create a clean list for user
        var bookings = bookedRooms.GroupBy(a => a.BookingId);

        foreach (var booking in bookings)
        {
            //Print out bookingId and name of customer
            Console.WriteLine(
                $"Bokning {booking.Key}: {booking.First().CustomerName}, "
                    + $"Ankomst: {booking.First().BookedArrival:yyyy-MM-dd} - "
                    + $"Avfärd: {booking.First().BookedCheckout:yyyy-MM-dd}"
            );

            //Then list all rooms linked to that bookingId
            foreach (BookedRoom room in booking)
            {
                string guestWord = room.GuestCount > 1 ? "gäster" : "gäst";
                Console.WriteLine($"    {room.StandardDescription}, {room.GuestCount} {guestWord}");
            }
            Console.WriteLine();
        }
    }

    public static int ReadBookingNumber(List<BookedRoom> bookedRooms)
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
