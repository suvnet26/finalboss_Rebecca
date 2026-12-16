namespace finalboss_Rebecca.Tests;

public class RoomServiceTests
{
    [Fact]
    public void FindAvailableRooms_BookingsOnDifferentNights_ReturnsOneFreeRoom()
    {
        //Arrange
        DateTime arrival = DateTime.Today.AddDays(10);
        DateTime departure = arrival.AddDays(4);
        var fake = new FakeRoomRepository
        {
            Standards =
            [
                new Standard
                {
                    Id = 1,
                    Description = "Enkelrum",
                    Beds = 1,
                    Price = 895,
                    Quantity = 2,
                },
            ],
            BookedPeriods =
            [
                new BookedPeriod
                {
                    StandardId = 1,
                    BookedArrival = arrival,
                    BookedCheckout = arrival.AddDays(1),
                },
                new BookedPeriod
                {
                    StandardId = 1,
                    BookedArrival = arrival.AddDays(1),
                    BookedCheckout = arrival.AddDays(2),
                },
                new BookedPeriod
                {
                    StandardId = 1,
                    BookedArrival = arrival.AddDays(2),
                    BookedCheckout = departure,
                },
            ],
        };
        var service = new RoomService(fake);

        //Act
        List<AvailableStandard> availableStandards = service.FindAvailableRooms(arrival, departure);
        //Assert
        Assert.Equal(1, availableStandards[0].FreeRooms);
    }

    [Fact]
    public void FindAvailableRooms_DepartureBeforeArrival_ThrowsArgumentException()
    {
        // Arrange
        DateTime arrival = DateTime.Today.AddDays(10);
        DateTime departure = arrival.AddDays(-2);
        var fake = new FakeRoomRepository();
        var service = new RoomService(fake);

        // Act, Assert
        Assert.Throws<ArgumentException>(() => service.FindAvailableRooms(arrival, departure));
    }

    [Fact]
    public void FindAvailableRooms_ArrivalBeforeToday_ThrowsArgumentException()
    {
        // Arrange
        DateTime arrival = DateTime.Today.AddDays(-1);
        DateTime departure = arrival.AddDays(2);
        var fake = new FakeRoomRepository();
        var service = new RoomService(fake);

        // Act, Assert
        Assert.Throws<ArgumentException>(() => service.FindAvailableRooms(arrival, departure));
    }

    [Fact]
    public void FindAvailableRooms_BothRoomsBookedSameNight_ReturnsZeroFreeRooms()
    {
        //Arrange
        DateTime arrival = DateTime.Today.AddDays(10);
        DateTime departure = arrival.AddDays(4);
        var fake = new FakeRoomRepository
        {
            Standards =
            [
                new Standard
                {
                    Id = 1,
                    Description = "Enkelrum",
                    Beds = 1,
                    Price = 895,
                    Quantity = 2,
                },
            ],
            BookedPeriods =
            [
                new BookedPeriod
                {
                    StandardId = 1,
                    BookedArrival = arrival,
                    BookedCheckout = arrival.AddDays(4),
                },
                new BookedPeriod
                {
                    StandardId = 1,
                    BookedArrival = arrival,
                    BookedCheckout = arrival.AddDays(4),
                },
            ],
        };
        var service = new RoomService(fake);

        //Act
        List<AvailableStandard> availableStandards = service.FindAvailableRooms(arrival, departure);
        //Assert
        Assert.Equal(0, availableStandards[0].FreeRooms);
    }

    [Fact]
    public void FindAvailableRooms_MoreBookingsThanActiveRooms_ReturnsZeroFreeRooms()
    {
        //Arrange
        DateTime arrival = DateTime.Today.AddDays(10);
        DateTime departure = arrival.AddDays(2);
        var booking = new BookedPeriod
        {
            StandardId = 1,
            BookedArrival = arrival,
            BookedCheckout = departure,
        };
        var fake = new FakeRoomRepository
        {
            Standards = [new Standard { Id = 1, Quantity = 1 }],
            BookedPeriods = [booking, booking],
        };
        var service = new RoomService(fake);

        //Act
        List<AvailableStandard> availableStandards = service.FindAvailableRooms(arrival, departure);

        //Assert
        Assert.Equal(0, availableStandards[0].FreeRooms);
    }
}
