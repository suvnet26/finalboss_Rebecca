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

    List<BookedRoom> GetCheckedInRooms();

    List<string> CheckInAndAssignRooms(List<BookedRoom> selectedRooms);

    void CheckOutBooking(int bookingId);

    List<BookedRoom> GetCancellableBookings(DateTime date);

    void CancellBooking(int bookingId);
}
