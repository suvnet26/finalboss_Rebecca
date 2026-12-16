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

    public int AddCustomer(string name, string phoneNumber, string? email)
    {
        var sql = """"
            INSERT INTO Customer (Name, PhoneNumber, Email)
            VALUES (@name, @phoneNumber, @email);
            SELECT LAST_INSERT_ID();
            """";
        using var connection = new MySqlConnection(_connectionString);
        var id = connection.ExecuteScalar<int>(
            sql,
            new
            {
                name,
                phoneNumber,
                email,
            }
        );
        return id;
    }
}
