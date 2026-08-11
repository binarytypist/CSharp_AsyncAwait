namespace OrderProcessingSystem.Configuration;

public static class DatabaseConfig
{
    public const string ConnectionString =
        "Host=localhost;" +
        "Port=5434;" +
        "Database=OrderProcessingDB;" +
        "Username=postgres;" +
        "Password=postgres;";
}