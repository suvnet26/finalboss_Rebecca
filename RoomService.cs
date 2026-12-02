public class RoomService
{
    private readonly RoomRepository _roomRepository = new RoomRepository();

    public List<AvailableStandard> FindAvailableRooms(DateTime arrival, DateTime departure)
    {
        if (arrival < DateTime.Today)
        {
            throw new ArgumentException("Ankomstdatum kan inte vara bakåt i tiden.");
        }
        if (departure <= arrival)
        {
            throw new ArgumentException("Avresa måste vara efter ankomst");
        }
        List<Standard> standards = _roomRepository.GetStandards();
        List<BookedPeriod> bookings = _roomRepository.GetActiveBookings(arrival, departure);
        List<AvailableStandard> result = new List<AvailableStandard>();
        foreach (Standard standard in standards)
        {
            int maxRoomsBookedOneNight = 0;
            for (DateTime night = arrival; night < departure; night = night.AddDays(1))
            {
                int bookedThisNight = 0;
                foreach (BookedPeriod booking in bookings)
                {
                    //Checks if guest is supoesed to check
                    // in on any of the nights we try to book
                    // or if a guest are booked to deparure after the same nigths
                    if (
                        booking.StandardId == standard.Id
                        && booking.BookedArrival <= night
                        && booking.BookedCheckout > night
                    )
                    {
                        bookedThisNight++;
                    }
                }
                if (bookedThisNight > maxRoomsBookedOneNight)
                    maxRoomsBookedOneNight = bookedThisNight;
            }
            result.Add(
                new AvailableStandard
                {
                    Standard = standard,
                    FreeRooms = standard.Quantity - maxRoomsBookedOneNight,
                }
            );
        }
        return result;
    }
}
