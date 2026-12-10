public class CustomerService
{
    private const int MinPhoneLength = 8;
    private const int MaxPhoneLength = 15;
    private readonly CustomerRepository _customerRepository = new CustomerRepository();

    private string CleanAndCheckPhoneNumber(string phoneNumber)
    {
        string digits = "";
        foreach (char c in phoneNumber)
        {
            if (char.IsDigit(c))
            {
                digits += c;
            }
        }
        Guard.PhoneNumberLengthCheck(digits, MinPhoneLength, MaxPhoneLength);
        return digits;
    }

    public Customer? SearchCustomerToBooking(string phoneNumber)
    {
        string cleanNumber = CleanAndCheckPhoneNumber(phoneNumber);
        Customer? customer = _customerRepository.SearchCustomer(cleanNumber);

        return customer;
    }

    public int CreateCustomer(string name, string phoneNumber, string? email)
    {
        string cleanNumber = CleanAndCheckPhoneNumber(phoneNumber);
        int customerId = _customerRepository.AddCustomer(name, cleanNumber, email);
        return customerId;
    }
}
