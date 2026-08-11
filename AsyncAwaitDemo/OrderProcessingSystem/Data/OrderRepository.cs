using Npgsql;
using OrderProcessingSystem.Models;

namespace OrderProcessingSystem.Data;

public class OrderRepository
{
    private readonly string _connectionString;

    public OrderRepository(string connectionString)
    {
        _connectionString = connectionString;
    }

    public async Task<List<Order>> GetPendingOrdersAsync(
        CancellationToken cancellationToken)
    {
        await using NpgsqlConnection connection =
            new(_connectionString);

        await connection.OpenAsync(
            cancellationToken
        );

        const string sql = """
            SELECT
                id,
                customer_id,
                amount,
                status
            FROM Orders
            WHERE status = 'Pending'
            ORDER BY id
            LIMIT 100;
            """;

        await using NpgsqlCommand command =
            new(sql, connection);

        List<Order> orders = [];

        await using NpgsqlDataReader reader =
            await command.ExecuteReaderAsync(
                cancellationToken
            );

        while (
            await reader.ReadAsync(
                cancellationToken
            ))
        {
            orders.Add(
                new Order(
                    reader.GetInt32(0),
                    reader.GetInt32(1),
                    reader.GetDecimal(2),
                    reader.GetString(3)
                )
            );
        }

        return orders;
    }

    public async Task MarkAsCompletedAsync(
        int orderId,
        CancellationToken cancellationToken)
    {
        await using NpgsqlConnection connection =
            new(_connectionString);

        await connection.OpenAsync(
            cancellationToken
        );

        const string sql = """
            UPDATE Orders
            SET status = 'Completed'
            WHERE id = @id;
            """;

        await using NpgsqlCommand command =
            new(sql, connection);

        command.Parameters.AddWithValue(
            "id",
            orderId
        );

        await command.ExecuteNonQueryAsync(
            cancellationToken
        );
    }
}