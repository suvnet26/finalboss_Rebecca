public class BookingService
{
    private readonly BookingRepository _bookingRepository = new BookingRepository();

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
}
