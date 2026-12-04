public class BookingService
{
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
}
