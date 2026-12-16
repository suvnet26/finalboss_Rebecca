public class BookedRoom
{
    public int RoomToBookingId { get; set; }
    public int BookingId { get; set; }
    public string CustomerName { get; set; } = "";

    public int StandardId { get; set; }
    public string StandardDescription { get; set; } = "";
    public int GuestCount { get; set; }
    public DateTime BookedCheckout { get; set; }
    public DateTime BookedArrival { get; set; }
    public string RoomNumber { get; set; } = "";
}
