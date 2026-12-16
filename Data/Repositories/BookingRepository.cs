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

    public List<BookedRoom> GetTodaysArrivals(DateTime date)
    {
        var sql = """
            SELECT rtb.Bookingid, rtb.GuestCount, s.Description AS StandardDescription, 
            rtb.StandardId, c.Name AS CustomerName, rtb.Id AS RoomToBookingId, 
            rtb.BookedCheckOut, rtb.BookedArrival
            From RoomToBooking rtb
            JOIN Standard s on rtb.StandardId = s.Id
            JOIN Booking b on rtb.BookingId = b.Id
            JOIN Customer c on b.CustomerId = c.Id
            Where b.Status = 'Confirmed' And rtb.BookedArrival = @date And rtb.CheckIn IS NULL
            Order by c.Name ASC;
            """;
        using var connection = new MySqlConnection(_connectionString);

        var todaysArrivals = connection.Query<BookedRoom>(sql, new { date });
        return todaysArrivals.ToList();
    }

    public List<BookedRoom> GetCheckedInRooms()
    {
        var sql = """
            SELECT rtb.Bookingid, rtb.GuestCount, s.Description AS StandardDescription, 
            rtb.StandardId, c.Name AS CustomerName, rtb.Id AS RoomToBookingId, 
            rtb.BookedCheckout, rtb.BookedArrival, r.RoomNumber
            From RoomToBooking rtb
            JOIN Standard s on rtb.StandardId = s.Id
            JOIN Booking b on rtb.BookingId = b.Id
            JOIN Customer c on b.CustomerId = c.Id
            LEFT JOIN Room r on rtb.RoomId = r.Id
            Where rtb.CheckIn IS NOT NULL AND rtb.CheckOut IS NULL
            Order by c.Name ASC;
            """;
        using var connection = new MySqlConnection(_connectionString);

        var checkedInRooms = connection.Query<BookedRoom>(sql);
        return checkedInRooms.ToList();
    }

    public List<string> CheckInAndAssignRooms(List<BookedRoom> selectedRooms)
    {
        List<string> roomNumbers = [];
        using var connection = new MySqlConnection(_connectionString);
        connection.Open();
        using var transaction = connection.BeginTransaction();
        foreach (BookedRoom selectedRoom in selectedRooms)
        {
            var sqlRoom = """
                SELECT Room.Id, Room.RoomNumber From Room
                WHERE Room.Id NOT IN (
                SELECT RoomToBooking.RoomId
                FROM RoomToBooking
                WHERE RoomToBooking.RoomId IS NOT NULL
                AND RoomToBooking.CheckIn IS NOT NULL
                AND RoomToBooking.CheckOut IS NULL
                )
                AND Room.StandardId = @standardId
                AND Room.IsActive = TRUE
                LIMIT 1
                """;
            Room? room = connection.QueryFirstOrDefault<Room>(
                sqlRoom,
                new { standardId = selectedRoom.StandardId },
                transaction
            );

            if (room == null)
            {
                throw new InvalidOperationException("Det finns inget ledigt rum av rätt standard.");
            }

            var sqlCheckIn = """
                UPDATE RoomToBooking 
                SET CheckIn = NOW(), RoomId = @roomId
                WHERE Id = @roomToBookingId;

                """;

            connection.Execute(
                sqlCheckIn,
                new { roomId = room.Id, roomToBookingId = selectedRoom.RoomToBookingId },
                transaction
            );

            roomNumbers.Add(room.RoomNumber);
        }

        transaction.Commit();
        return roomNumbers;
    }

    public void CheckOutBooking(int bookingId)
    {
        using var connection = new MySqlConnection(_connectionString);

        var sql = """
            UPDATE RoomToBooking
            SET CheckOut = NOW()
            WHERE BookingId = @bookingId AND Checkin IS NOT NULL AND CheckOut IS NULL
            """;
        connection.Execute(sql, new { bookingId });
    }

    public List<BookedRoom> GetCancellableBookings(DateTime date)
    {
        var sql = """
            SELECT rtb.Bookingid, rtb.GuestCount, s.Description AS StandardDescription, 
            rtb.StandardId, c.Name AS CustomerName, rtb.Id AS RoomToBookingId,
            rtb.BookedArrival, rtb.BookedCheckOut
            From RoomToBooking rtb
            JOIN Standard s on rtb.StandardId = s.Id
            JOIN Booking b on rtb.BookingId = b.Id
            JOIN Customer c on b.CustomerId = c.Id
            Where b.Status = 'Confirmed' And rtb.BookedArrival >= @date And rtb.CheckIn IS NULL
            Order by c.Name ASC;
            """;
        using var connection = new MySqlConnection(_connectionString);

        var cancellableBookings = connection.Query<BookedRoom>(sql, new { date });
        return cancellableBookings.ToList();
    }

    public void CancellBooking(int bookingId)
    {
        using var connection = new MySqlConnection(_connectionString);

        var sql = """
            UPDATE Booking
            SET Status = 'Cancelled'
            WHERE Id = @bookingId 
            AND Status = 'Confirmed'
            """;
        connection.Execute(sql, new { bookingId });
    }
}
