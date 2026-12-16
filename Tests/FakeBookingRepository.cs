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

    public List<BookedRoom> GetTodaysArrivals(DateTime date)
    {
        return [];
    }

    public List<BookedRoom> GetCheckedInRooms()
    {
        return [];
    }

    public List<string> CheckInAndAssignRooms(List<BookedRoom> selectedRooms)
    {
        return [];
    }

    public void CheckOutBooking(int bookingId) { }

    public List<BookedRoom> GetCancellableBookings(DateTime date)
    {
        return [];
    }

    public void CancellBooking(int bookingId) { }
}
