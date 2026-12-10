internal static class DatabaseConfig
{
    //Reads the connection string from the .env file (never committed to git)
    public static string GetConnectionString()
    {
        DotNetEnv.Env.TraversePath().Load();

        string? connectionString = Environment.GetEnvironmentVariable("DB_CONNECTION");

        if (string.IsNullOrWhiteSpace(connectionString))
        {
            throw new InvalidOperationException("DB_CONNECTION saknas i .env-filen.");
        }

        return connectionString;
    }
}
