// Places the DatabaseConfig class inside
// the Configuration namespace.
//
// Configuration classes contain application
// configuration values.
namespace CustomerSyncProcessor.Configuration;


// static means we don't create an instance of
// DatabaseConfig.
//
// We access the value directly:
//
// DatabaseConfig.ConnectionString
public static class DatabaseConfig
{
    // const means this value is a compile-time constant.
    //
    // public means other classes can access it.
    //
    // ConnectionString contains the information
    // required to connect to PostgreSQL.
    //
    // Example:
    //
    // DatabaseConfig.ConnectionString
    //
    // returns the complete connection string.
    public const string ConnectionString =
        
        // PostgreSQL server address.
        "Host=localhost;" +

        // PostgreSQL port.
        //
        // Your PostgreSQL instance is running
        // on port 5434.
        "Port=5434;" +

        // Name of the database we want to use.
        "Database=CustomerSyncDB;" +

        // PostgreSQL username.
        "Username=postgres;" +

        // passwords.
        "Password=postgres;";
}