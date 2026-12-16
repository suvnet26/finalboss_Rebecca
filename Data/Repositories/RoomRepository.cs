using Dapper;
using MySqlConnector;

public class RoomRepository : IRoomRepository
{
    private readonly string _connectionString = DatabaseConfig.GetConnectionString();

    public List<BookedPeriod> GetActiveBookings(DateTime arrival, DateTime departure)
    {
        //Sql What to get from database
        string sql = """
               SELECT rtb.StandardId, rtb.BookedArrival, rtb.BookedCheckOut
                FROM RoomToBooking rtb
                JOIN Booking b on rtb.BookingId = b.Id
                WHERE b.Status <> 'Cancelled'
                AND rtb.CheckOut IS NULL
                AND rtb.BookedArrival < @departure
                AND rtb.BookedCheckOut > @arrival
                
            """;
        // Connection to mariadb
        using var connection = new MySqlConnection(_connectionString);
        //utför queryt
        var bookings = connection.Query<BookedPeriod>(sql, new { arrival, departure });
        // return to list
        return bookings.ToList();
    }

    public List<Standard> GetStandards()
    {
        //Quantity is the number of active rooms, closed rooms can't be booked
        string sql = """
            SELECT s.Id, s.Description, s.Beds, s.Price,
            (SELECT COUNT(*) FROM Room r
            WHERE r.StandardId = s.Id AND r.IsActive = TRUE) AS Quantity
            FROM Standard s
            ORDER BY s.Id;
            """;
        using var connection = new MySqlConnection(_connectionString);
        var standards = connection.Query<Standard>(sql);
        return standards.ToList();
    }

    public List<RoomOverview> GetRooms()
    {
        string sql = """
            SELECT r.Id, r.RoomNumber, r.IsActive, s.Description AS StandardDescription
            FROM Room r
            JOIN Standard s ON r.StandardId = s.Id
            ORDER BY r.RoomNumber;
            """;
        using var connection = new MySqlConnection(_connectionString);
        var rooms = connection.Query<RoomOverview>(sql);
        return rooms.ToList();
    }

    public void SetRoomActive(int roomId, bool isActive)
    {
        string sql = """
            UPDATE Room
            SET IsActive = @isActive
            WHERE Id = @roomId;
            """;
        using var connection = new MySqlConnection(_connectionString);
        connection.Execute(sql, new { roomId, isActive });
    }
}
