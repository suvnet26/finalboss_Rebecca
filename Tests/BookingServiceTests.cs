public class BookingServiceTests
{
    [Fact]
    public void CalculatePrice_TwoRoomsThreeNights_ReturnsTotalPrice()
    {
        // Arrange
        DateTime arrival = DateTime.Today.AddDays(5);
        DateTime departure = arrival.AddDays(3);
        List<ChosenRoom> chosenRooms =
        [
            new ChosenRoom
            {
                Standard = new Standard { Price = 895 },
                GuestCount = 1,
            },
            new ChosenRoom
            {
                Standard = new Standard { Price = 1295 },
                GuestCount = 2,
            },
        ];
        var service = new BookingService(new FakeBookingRepository());
        // Act
        decimal price = service.CalculatePrice(chosenRooms, arrival, departure);
        // Assert
        Assert.Equal(6570m, price);
    }
}
