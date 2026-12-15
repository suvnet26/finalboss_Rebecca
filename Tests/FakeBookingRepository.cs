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

    public List<TodaysArrival> GetTodaysArrivals(DateTime date)
    {
        return [];
    }

    public List<string> CheckInAndAssaginRooms(List<TodaysArrival> selectedRooms)
    {
        return [];
    }
}
