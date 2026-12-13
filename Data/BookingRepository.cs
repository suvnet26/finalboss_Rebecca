using Dapper;
using MySqlConnector;

public class BookingRepository : IBookingRepository
{
    private readonly string _connectionString = DatabaseConfig.GetConnectionString();

    public int AddBooking(
        int customerId,
        List<ChosenRoom> chosenRooms,
        DateTime arrival,
        DateTime departure,
        decimal price
    )
    {
        var sqlBooking = """
            INSERT INTO Booking (CustomerId, Status, Price)
            VALUES (@customerId, 'Confirmed', @price);
            SELECT LAST_INSERT_ID();
            """;

        var sqlRoomToBooking = """

            INSERT INTO RoomToBooking(BookingId, StandardId, BookedArrival, BookedCheckOut, GuestCount)
            VALUES (@bookingId, @standardId, @arrival, @departure, @guestCount)

            """;
        using var connection = new MySqlConnection(_connectionString);
        connection.Open();
        using var transaction = connection.BeginTransaction();

        int bookingId = connection.ExecuteScalar<int>(
            sqlBooking,
            new { customerId, price },
            transaction
        );
        foreach (ChosenRoom room in chosenRooms)
        {
            connection.Execute(
                sqlRoomToBooking,
                new
                {
                    bookingId,
                    standardId = room.Standard.Id,
                    arrival,
                    departure,
                    guestCount = room.GuestCount,
                },
                transaction
            );
        }
        transaction.Commit();
        return bookingId;
    }

    public List<TodaysArrival> GetTodaysArrivals(DateTime date)
    {
        var sql = """
            SELECT rtb.Bookingid, rtb.GuestCount, s.Description AS StandardDescription, 
            rtb.StandardId, c.Name AS CustomerName, rtb.Id AS RoomToBookingId
            From RoomToBooking rtb
            JOIN Standard s on rtb.StandardId = s.Id
            JOIN Booking b on rtb.BookingId = b.Id
            JOIN Customer c on b.CustomerId = c.Id
            Where b.Status = 'Confirmed' And rtb.BookedArrival = @date And rtb.CheckIn IS NULL
            Order by c.Name ASC;
            """;
        using var connection = new MySqlConnection(_connectionString);
        var todaysArrivals = connection.Query<TodaysArrival>(sql, new { date });
        return todaysArrivals.ToList();
    }
}
