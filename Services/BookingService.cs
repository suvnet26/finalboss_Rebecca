public class BookingService
{
    private readonly IBookingRepository _bookingRepository;

    public BookingService(IBookingRepository bookingRepository)
    {
        _bookingRepository = bookingRepository;
    }

    public decimal CalculatePrice(
        List<ChosenRoom> chosenRooms,
        DateTime arrival,
        DateTime departure
    )
    {
        decimal price = 0;
        foreach (ChosenRoom room in chosenRooms)
        {
            price += room.Standard.Price;
        }
        TimeSpan nights = departure - arrival;
        price *= nights.Days;
        return price;
    }

    public int CreateBooking(
        int customerId,
        List<ChosenRoom> chosenRooms,
        DateTime arrival,
        DateTime departure
    )
    {
        decimal price = CalculatePrice(chosenRooms, arrival, departure);
        int bookingId = _bookingRepository.AddBooking(
            customerId,
            chosenRooms,
            arrival,
            departure,
            price
        );
        return bookingId;
    }

    public List<BookedRoom> GetArrivals()
    {
        List<BookedRoom> todaysArrivals = _bookingRepository.GetTodaysArrivals(DateTime.Today);
        return todaysArrivals;
    }

    public List<BookedRoom> GetCheckedInRooms()
    {
        List<BookedRoom> checkedInRooms = _bookingRepository.GetCheckedInRooms();
        return checkedInRooms;
    }

    public List<string> CheckInBooking(List<BookedRoom> selectedRooms)
    {
        List<string> roomNumber = _bookingRepository.CheckInAndAssignRooms(selectedRooms);
        return roomNumber;
    }

    public void CheckOutBooking(int bookingId)
    {
        _bookingRepository.CheckOutBooking(bookingId);
    }

    public List<BookedRoom> GetCancellableBookings()
    {
        List<BookedRoom> cancellable = _bookingRepository.GetCancellableBookings(DateTime.Today);
        return cancellable;
    }

    public void CancelBooking(int bookingId)
    {
        _bookingRepository.CancellBooking(bookingId);
    }
}
