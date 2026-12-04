public class CustomerService
{
    private const int MinPhoneLength = 8;
    private const int MaxPhoneLength = 15;
    private readonly CustomerRepository _customerRepository = new CustomerRepository();

    private string CleanPhoneNumber(string phoneNumber)
    {
        string digits = "";
        foreach (char c in phoneNumber)
        {
            if (char.IsDigit(c))
            {
                digits += c;
            }
        }
        return digits;
    }

    public Customer? SearchCustomerToBooking(string phoneNumber)
    {
        string cleanNumber = CleanPhoneNumber(phoneNumber);
        Guard.PhoneNumberLengthCheck(cleanNumber, MinPhoneLength, MaxPhoneLength);
        Customer? customer = _customerRepository.SearchCustomer(cleanNumber);

        return customer;
    }
    // public string
}
