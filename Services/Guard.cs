public static class Guard
{
    public static void PhoneNumberLengthCheck(string cleanNumber, int min, int max)
    {
        if (cleanNumber.Length < min || cleanNumber.Length > max)
        {
            throw new ArgumentException($"Telefonnumret måste ha {min} - {max} siffror.");
        }
    }

    public static void CheckBookingDates(DateTime arrival, DateTime departure)
    {
        if (arrival < DateTime.Today)
        {
            throw new ArgumentException("Ankomstdatum kan inte vara bakåt i tiden.");
        }

        if (departure <= arrival)
        {
            throw new ArgumentException("Avresa måste vara efter ankomst");
        }
    }

    public static void CheckReview(int rating, string comment)
    {
        if (rating < 1 || rating > 5)
        {
            throw new ArgumentException("Betyget måste vara mellan 1 och 5.");
        }

        //Comment is VARCHAR(500) in the database
        if (comment.Length > 500)
        {
            throw new ArgumentException("Kommentaren får vara max 500 tecken.");
        }
    }
}
