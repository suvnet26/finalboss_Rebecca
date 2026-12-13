public class RoomService
{
    private readonly IRoomRepository _roomRepository;

    public RoomService(IRoomRepository roomRepository)
    {
        _roomRepository = roomRepository;
    }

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
            //Sort bookings for specifik standard
            List<BookedPeriod> standardBookings = bookings
                .Where(b => b.StandardId == standard.Id)
                .ToList();
            //Sort out standard where no booking
            if (standardBookings.Count == 0)
            {
                result.Add(
                    new AvailableStandard { Standard = standard, FreeRooms = standard.Quantity }
                );
                continue;
            }
            int maxRoomsBookedOneNight = 0;
            for (DateTime night = arrival; night < departure; night = night.AddDays(1))
            {
                int bookedThisNight = 0;
                foreach (BookedPeriod booking in standardBookings)
                {
                    if (booking.BookedArrival <= night && booking.BookedCheckout > night)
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
