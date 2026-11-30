using Dapper;
using MySqlConnector;

public class RoomRepository
{
    private readonly string _connectionString = DatabaseConfig.GetConnectionString();

    public List<Room> GetAvailableRooms(DateTime arrival, DateTime departure)
    {
        //Sql Vad vill vi hämta ut
        string sql = """
        SELECT Room.Id, Room.RoomNumber, Standard.Name AS Standard, Standard.Price, Standard.Beds 
FROM Room
JOIN Standard ON Room.StandardId = Standard.Id
WHERE Room.Id NOT IN (
SELECT RoomToBooking.RoomId 
FROM RoomToBooking
JOIN Booking ON RoomToBooking.BookingId = Booking.Id
WHERE Booking.Status <> 'Cancelled'
AND RoomToBooking.BookedArrival < @departure
AND RoomToBooking.BookedCheckOut > @arrival
)
""";
        // Connection to mariadb
        using var connection = new MySqlConnection(_connectionString);
        //utför queryt
        var rooms = connection.Query<Room>(sql, new { arrival, departure });
        // retunera till listan
        return rooms.ToList();
    }
}
