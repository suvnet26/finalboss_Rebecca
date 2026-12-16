class BookingMenu
{
    //Methods for Booking
    private readonly BookingService _bookingService;
    private readonly RoomService _roomService;
    private readonly CustomerService _customerService;

    public BookingMenu(
        BookingService bookingService,
        RoomService roomService,
        CustomerService customerService
    )
    {
        _bookingService = bookingService;
        _roomService = roomService;
        _customerService = customerService;
    }
}
