public interface IBookingRepository
{
    int AddBooking(
        int customerId,
        List<ChosenRoom> chosenRooms,
        DateTime arrival,
        DateTime departure,
        decimal price
    );
    List<BookedRoom> GetTodaysArrivals(DateTime date);
    public List<string> CheckInAndAssignRooms(List<BookedRoom> selectedRooms);
}
