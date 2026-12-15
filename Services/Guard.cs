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
}
