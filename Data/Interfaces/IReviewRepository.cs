public interface IReviewRepository
{
    List<CustomerReview> GetReviews();
    List<BookedRoom> GetReviewableBookings();
    void AddReview(int bookingId, int rating, string comment);
}
