
using Npgsql;

// Gives access to our Customer record.
using CustomerSyncProcessor.Models;


// Places this class inside the Data namespace.
//
// Repository classes are responsible for communicating
// with the database.
namespace CustomerSyncProcessor.Data;


// Repository responsible for reading and updating
// Customer data in PostgreSQL.
public class CustomerRepository
{
    // Stores the PostgreSQL connection string.
    //
    // readonly means this value can be assigned only
    // during initialization or inside the constructor.
    //
    // The connection string is injected from outside
    // through the constructor.
    private readonly string _connectionString;


    // Constructor.
    //
    // The caller provides the connection string.
    //
    // This is a simple form of Dependency Injection:
    //
    // CustomerRepository does not create the
    // connection string itself.
    public CustomerRepository(
        string connectionString)
    {
        // Store the injected connection string
        // inside the private field.
        _connectionString = connectionString;
    }


    // ============================================================
    // GET BATCH
    // ============================================================
    //
    // Gets a batch of unsynchronized customers.
    //
    // Task<List<Customer>> means:
    //
    // "This method runs asynchronously and eventually
    // returns a List<Customer>."
    public async Task<List<Customer>> GetBatchAsync(
        int lastId,
        int batchSize,
        CancellationToken cancellationToken)
    {
        // Open the PostgreSQL connection asynchronously.
        //
        // await means we wait for PostgreSQL without
        // blocking the current thread.
        //
        // await using automatically disposes the connection
        // when this method finishes.
        await using NpgsqlConnection connection =
            await OpenConnectionAsync(
                cancellationToken
            );


        // Create the SQL command.
        //
        // This method prepares:
        //
        // SELECT ...
        // WHERE ...
        // LIMIT ...
        //
        // and adds the required parameters.
        await using NpgsqlCommand command =
            CreateBatchCommand(
                connection,
                lastId,
                batchSize
            );


        // Execute the SQL command and read the results.
        //
        // The returned rows are converted into
        // Customer objects.
        return await ReadCustomersAsync(
            command,
            cancellationToken
        );
    }


    // ============================================================
    // OPEN DATABASE CONNECTION
    // ============================================================
    //
    // Opens a connection to PostgreSQL asynchronously.
    private async Task<NpgsqlConnection> OpenConnectionAsync(
        CancellationToken cancellationToken)
    {
        // Create a PostgreSQL connection using
        // the connection string injected into
        // the constructor.
        NpgsqlConnection connection =
            new(_connectionString);


        // Open the database connection asynchronously.
        //
        // CancellationToken allows the operation
        // to be cancelled while connecting.
        await connection.OpenAsync(
            cancellationToken
        );


        // Return the opened connection to the caller.
        return connection;
    }


    // ============================================================
    // CREATE SQL COMMAND
    // ============================================================
    //
    // Creates the SQL command used to retrieve
    // the next batch of customers.
    //
    // static means this method does not need access
    // to instance fields such as _connectionString.
    private static NpgsqlCommand CreateBatchCommand(
        NpgsqlConnection connection,
        int lastId,
        int batchSize)
    {
        // SQL query used to retrieve customers.
        //
        // Triple quotes """ allow us to write
        // multi-line SQL cleanly.
        const string sql = """
            SELECT
                id,
                name,
                email,
                isSynced,
                lastSyncedAt
            FROM Customers

            -- Only retrieve customers that
            -- have not been synchronized yet.
            WHERE isSynced = FALSE

              -- Keyset pagination.
              --
              -- Only retrieve customers whose ID
              -- is greater than the last processed ID.
              AND id > @lastId

            -- Always process customers in ID order.
            ORDER BY id

            -- Only retrieve the requested number
            -- of customers.
            LIMIT @batchSize;
            """;


        // Create the PostgreSQL command.
        //
        // The command contains:
        //
        // 1. SQL query
        // 2. Database connection
        NpgsqlCommand command =
            new(sql, connection);


        // Add the @lastId parameter.
        //
        // Example:
        //
        // lastId = 100
        //
        // PostgreSQL receives:
        //
        // id > 100
        //
        // Parameters are safer than building SQL
        // using string concatenation.
        command.Parameters.AddWithValue(
            "lastId",
            lastId
        );


        // Add the @batchSize parameter.
        //
        // Example:
        //
        // batchSize = 100
        //
        // PostgreSQL receives:
        //
        // LIMIT 100
        command.Parameters.AddWithValue(
            "batchSize",
            batchSize
        );


        // Return the prepared command.
        return command;
    }


    // ============================================================
    // READ CUSTOMERS
    // ============================================================
    //
    // Executes the SQL command and converts
    // database rows into Customer objects.
    private static async Task<List<Customer>> ReadCustomersAsync(
        NpgsqlCommand command,
        CancellationToken cancellationToken)
    {
        // Create an empty list where we will store
        // the customers returned from PostgreSQL.
        List<Customer> customers = [];


        // Execute the SQL query asynchronously.
        //
        // The result is an NpgsqlDataReader.
        //
        // The reader allows us to read the database
        // result row by row.
        //
        // await using automatically disposes the reader.
        await using NpgsqlDataReader reader =
            await command.ExecuteReaderAsync(
                cancellationToken
            );


        // Read one database row at a time.
        //
        // ReadAsync() returns true while another row
        // is available.
        //
        // It returns false when there are no more rows.
        while (
            await reader.ReadAsync(
                cancellationToken
            ))
        {
            // Convert the current database row
            // into a Customer object.
            //
            // Then add that Customer to our list.
            customers.Add(
                MapCustomer(reader)
            );
        }


        // Return all customers that were read
        // from the current batch.
        return customers;
    }


    // ============================================================
    // MAP DATABASE ROW
    // ============================================================
    //
    // Converts one PostgreSQL row into
    // one Customer object.
    //
    // Example database row:
    //
    // 1 | Sammit | sammit@example.com | false | NULL
    //
    // becomes:
    //
    // new Customer(
    //     1,
    //     "Sammit",
    //     "sammit@example.com",
    //     false,
    //     null
    // )
    private static Customer MapCustomer(
        NpgsqlDataReader reader)
    {
        // Create a Customer object using values
        // from the current database row.
        return new Customer(

            // Column 0 → id
            reader.GetInt32(0),

            // Column 1 → name
            reader.GetString(1),

            // Column 2 → email
            reader.GetString(2),

            // Column 3 → isSynced
            reader.GetBoolean(3),

            // Column 4 → lastSyncedAt
            //
            // Database NULL cannot directly be converted
            // to DateTime.
            //
            // So first check whether the value is NULL.
            reader.IsDBNull(4)

                // If NULL → use null.
                ? null

                // Otherwise → convert it to DateTime.
                : reader.GetDateTime(4)
        );
    }


    // ============================================================
    // MARK CUSTOMER AS SYNCHRONIZED
    // ============================================================
    //
    // Updates one customer after successful
    // synchronization with the external API.
    public async Task MarkAsSyncedAsync(
        int customerId,
        CancellationToken cancellationToken)
    {
        // Open PostgreSQL asynchronously.
        await using NpgsqlConnection connection =
            await OpenConnectionAsync(
                cancellationToken
            );


        // SQL statement that marks the customer
        // as successfully synchronized.
        const string sql = """
            UPDATE Customers
            SET
                isSynced = TRUE,
                lastSyncedAt = CURRENT_TIMESTAMP
            WHERE id = @id;
            """;


        // Create the SQL command.
        await using NpgsqlCommand command =
            new(sql, connection);


        // Add the customer ID as a parameter.
        //
        // Example:
        //
        // customerId = 25
        //
        // PostgreSQL receives:
        //
        // WHERE id = 25
        command.Parameters.AddWithValue(
            "id",
            customerId
        );


        // Execute the UPDATE statement asynchronously.
        //
        // ExecuteNonQueryAsync() is used because
        // we are not expecting rows back.
        //
        // It returns the number of affected rows.
        await command.ExecuteNonQueryAsync(
            cancellationToken
        );
    }
}