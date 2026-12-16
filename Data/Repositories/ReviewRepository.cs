using Dapper;
using MySqlConnector;

public class ReviewRepository
{
    private readonly string _connectionString = DatabaseConfig.GetConnectionString();
}
