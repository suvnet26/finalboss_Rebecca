using Dapper;
using MySqlConnector;

public class CustomerRepository
{
    private readonly string _connectionString = DatabaseConfig.GetConnectionString();

    public Customer? SearchCustomer(string phoneNumber)
    {
        string sql = """SELECT * FROM Customer WHERE PhoneNumber = @phoneNumber """;

        using var connection = new MySqlConnection(_connectionString);
        var customer = connection.QueryFirstOrDefault<Customer>(sql, new { phoneNumber });
        return customer;
    }
}
