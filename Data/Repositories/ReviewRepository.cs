using Dapper;
using MySqlConnector;

public class ReviewRepository : IReviewRepository
{
    private readonly string _connectionString = DatabaseConfig.GetConnectionString();

    public List<CustomerReview> GetReviews()
    {
        var sql = """
            SELECT c.Name AS CustomerName, r.Rating, r.Comment 
            FROM Review r
            JOIN Booking b on r.BookingId = b.Id
            JOIN Customer c On b.CustomerId = c.Id
            """;
        using var connection = new MySqlConnection(_connectionString);
        var reviews = connection.Query<CustomerReview>(sql);
        return reviews.ToList();
    }

    public List<BookedRoom> GetReviewableBookings()
    {
        //LEFT JOIN keeps bookings without a review, r.BookingId is NULL for those
        var sql = """
            SELECT rtb.BookingId, rtb.GuestCount, s.Description AS StandardDescription,
            rtb.StandardId, c.Name AS CustomerName, rtb.Id AS RoomToBookingId,
            rtb.BookedArrival, rtb.BookedCheckOut
            FROM RoomToBooking rtb
            JOIN Standard s ON rtb.StandardId = s.Id
            JOIN Booking b ON rtb.BookingId = b.Id
            JOIN Customer c ON b.CustomerId = c.Id
            LEFT JOIN Review r ON r.BookingId = b.Id
            WHERE rtb.CheckOut IS NOT NULL AND r.BookingId IS NULL
            ORDER BY c.Name ASC;
            """;
        using var connection = new MySqlConnection(_connectionString);
        var reviewableBookings = connection.Query<BookedRoom>(sql);
        return reviewableBookings.ToList();
    }

    public void AddReview(int bookingId, int rating, string comment)
    {
        var sql = """
            INSERT INTO Review (BookingId, Rating, Comment)
            VALUES (@bookingId, @rating, @comment);
            """;
        using var connection = new MySqlConnection(_connectionString);
        connection.Execute(
            sql,
            new
            {
                bookingId,
                rating,
                comment,
            }
        );
    }
}
