public class RoomService
{
    private readonly IRoomRepository _roomRepository;

    public RoomService(IRoomRepository roomRepository)
    {
        _roomRepository = roomRepository;
    }

    /// <summary>
    /// Returns a list with all rooms listed by standard. Every room is presented
    /// with a quantity to show how many of that kind are available to book
    /// during chosen period. Standard with no available rooms will be included
    /// and listed as 0.
    /// </summary>
    /// <param name="arrival">Day for arrival</param>
    /// <param name="departure">Day for departure</param>
    /// <returns> List with all rooms and how many are free to book</returns>
    /// <exception cref="ArgumentException">if departure is before or same as arrival
    /// or if arrival is before today</exception>
    public List<AvailableStandard> FindAvailableRooms(DateTime arrival, DateTime departure)
    {
        Guard.CheckBookingDates(arrival, departure);

        List<Standard> standards = _roomRepository.GetStandards();
        List<BookedPeriod> bookings = _roomRepository.GetActiveBookings(arrival, departure);
        List<AvailableStandard> result = new List<AvailableStandard>();

        //Go through all Standard in standards list and compare to existing bookings
        //to sort out how many rooms available in total
        foreach (Standard standard in standards)
        {
            //Filter bookings for specific standard
            List<BookedPeriod> standardBookings = bookings
                .Where(b => b.StandardId == standard.Id)
                .ToList();

            //Sort out all standards where no booking is overlapping
            if (standardBookings.Count == 0)
            {
                //Add them to list and mark all of them available
                result.Add(
                    new AvailableStandard { Standard = standard, FreeRooms = standard.Quantity }
                );
                continue;
            }

            //For all standard with booking, count total of booking for each night
            //during chosen period. For a room to be listed as available it must be
            // free every night during selected time frame.
            // maxRoomsBookedOneNight will hold the highest count of booking that will
            // occure during the whole period.
            // Compared to room quantity it will determine total rooms available.

            int maxRoomsBookedOneNight = 0;

            for (DateTime night = arrival; night < departure; night = night.AddDays(1))
            {
                //Checks every specific night and add bookingcounts to bookedThisNight
                //Will not count night where BookedCheckout is the same as night because
                // check out will occur during morning and check in new customer in evening.

                int bookedThisNight = 0;

                foreach (BookedPeriod booking in standardBookings)
                {
                    if (booking.BookedArrival <= night && booking.BookedCheckout > night)
                    {
                        bookedThisNight++;
                    }
                }

                //Saves the highest count on bookedThisNight
                if (bookedThisNight > maxRoomsBookedOneNight)
                    maxRoomsBookedOneNight = bookedThisNight;
            }

            //Add tested Standard to list with total room available
            result.Add(
                new AvailableStandard
                {
                    Standard = standard,
                    //Never below 0, a closed room can leave more bookings than rooms
                    FreeRooms = Math.Max(0, standard.Quantity - maxRoomsBookedOneNight),
                }
            );
        }

        return result;
    }

    public List<RoomOverview> GetRooms()
    {
        List<RoomOverview> rooms = _roomRepository.GetRooms();
        return rooms;
    }

    public void SetRoomActive(int roomId, bool isActive)
    {
        _roomRepository.SetRoomActive(roomId, isActive);
    }
}
