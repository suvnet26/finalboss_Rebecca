public class FakeBookingRepository : IBookingRepository
{
    public int AddBooking(
        int customerId,
        List<ChosenRoom> chosenRooms,
        DateTime arrival,
        DateTime departure,
        decimal price
    )
    {
        return 1;
    }
}
