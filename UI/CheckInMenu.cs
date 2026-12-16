class CheckInMenu
{
    //Methods for checkin and -out
    private readonly BookingService _bookingService;

    public CheckInMenu(BookingService bookingService)
    {
        _bookingService = bookingService;
    }
}
