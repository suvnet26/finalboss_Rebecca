class ReviewMenu
{
    private readonly ReviewService _reviewService;

    public ReviewMenu(ReviewService reviewService)
    {
        _reviewService = reviewService;
    }

    public void ReadOrWriteReview()
    {
        while (true)
        {
            Console.Clear();
            Console.WriteLine("--- Recensioner ---");

            Console.WriteLine(
                "1.Läs recensioner   2.Skriv recensioner  3.Tillbaka till huvudmenyn"
            );
            string choice = ConsoleInputReader.ReadNonEmptyText("Välj: ");
            switch (choice)
            {
                case "1":

                    ShowReviews();
                    return;

                case "2":

                    WriteReview();
                    return;

                case "3":

                    return;

                default:

                    Console.WriteLine("Ogiltigt val, försök igen.");
                    ConsoleInputReader.WaitForAnyKey();
                    break;
            }
        }
    }

    private void ShowReviews()
    {
        Console.Clear();
        Console.WriteLine("--- Recensioner ---");

        List<CustomerReview> reviews = _reviewService.GetReviews();

        //Go back to menu if no review is found
        if (reviews.Count == 0)
        {
            Console.WriteLine("Det finns inga recensioner att visa.");
            return;
        }

        foreach (CustomerReview review in reviews)
        {
            Console.WriteLine();
            Console.WriteLine($"{review.CustomerName}, betyg {review.Rating}/5");
            Console.WriteLine($"    {review.Comment}");
        }
    }

    /// <summary>
    /// Lets the user pick a checked out booking without a review,
    /// then saves a rating and a comment for it.
    /// </summary>
    private void WriteReview()
    {
        Console.Clear();
        Console.WriteLine("--- Skriv recension ---");

        List<BookedRoom> reviewableBookings = _reviewService.GetReviewableBookings();

        //Go back to menu if no booking is found
        if (reviewableBookings.Count == 0)
        {
            Console.WriteLine("Det finns inga bokningar att recensera.");
            return;
        }

        BookingListHelper.ShowBookings(reviewableBookings);
        int bookingNumber = BookingListHelper.ReadBookingNumber(reviewableBookings);

        //Ask again until the review follows the rules in Guard
        while (true)
        {
            int rating = ConsoleInputReader.ReadInt("Betyg (1-5): ");
            string comment = ConsoleInputReader.ReadNonEmptyText("Kommentar: ");

            try
            {
                _reviewService.AddReview(bookingNumber, rating, comment);
                Console.WriteLine("Tack för din recension!");
                return;
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine(ex.Message);
            }
        }
    }
}
