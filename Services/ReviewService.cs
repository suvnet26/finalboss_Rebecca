public class ReviewService
{
    private readonly IReviewRepository _reviewRepository;

    public ReviewService(IReviewRepository reviewRepository)
    {
        _reviewRepository = reviewRepository;
    }

    public List<CustomerReview> GetReviews()
    {
        List<CustomerReview> customerReviews = _reviewRepository.GetReviews();
        return customerReviews;
    }

    public List<BookedRoom> GetReviewableBookings()
    {
        List<BookedRoom> reviewableBookings = _reviewRepository.GetReviewableBookings();
        return reviewableBookings;
    }

    public void AddReview(int bookingId, int rating, string comment)
    {
        Guard.CheckReview(rating, comment);
        _reviewRepository.AddReview(bookingId, rating, comment);
    }
}
