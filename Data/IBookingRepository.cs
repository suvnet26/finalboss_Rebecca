public interface IBookingRepository
{
    int AddBooking(
        int customerId,
        List<ChosenRoom> chosenRooms,
        DateTime arrival,
        DateTime departure,
        decimal price
    );
    List<TodaysArrival> GetTodaysArrivals(DateTime date);
    public List<string> CheckInAndAssaginRooms(List<TodaysArrival> selectedRooms);
}
