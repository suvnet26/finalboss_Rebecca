using Dapper;
using MySqlConnector;

public class RoomRepository : IRoomRepository
{
    private readonly string _connectionString = DatabaseConfig.GetConnectionString();

    public List<BookedPeriod> GetActiveBookings(DateTime arrival, DateTime departure)
    {
        //Sql Vad vill vi hämta ut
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
        // retunera till listan
        return bookings.ToList();
    }

    public List<Standard> GetStandards()
    {
        string sql = """"
            SELECT * FROM Standard
            """";
        using var connection = new MySqlConnection(_connectionString);
        var standards = connection.Query<Standard>(sql);
        return standards.ToList();
    }
}
