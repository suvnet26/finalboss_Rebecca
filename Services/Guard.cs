public static class Guard
{
    public static void PhoneNumberLengthCheck(string cleanNumber, int min, int max)
    {
        if (cleanNumber.Length < min || cleanNumber.Length > max)
        {
            throw new ArgumentException($"Telefonumret måste ha {min} - {max} siffror.");
        }
    }
}
