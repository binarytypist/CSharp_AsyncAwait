using OrderProcessingSystem.Configuration;
using OrderProcessingSystem.Data;
using OrderProcessingSystem.Services;
using OrderProcessingSystem.Workers;

namespace OrderProcessingSystem.Runner;

public static class OrderProcessingRunner
{
    public static async Task RunAsync()
    {
        OrderRepository repository =
            CreateRepository();

        using HttpClient httpClient = new();

        PaymentService payment =
            new(httpClient);

        InventoryService inventory =
            new(httpClient);

        OrderProcessor processor =
            new(
                payment,
                inventory,
                repository
            );

        OrderReaderService reader =
            new(repository);

        OrderWorker worker =
            new(processor);

        using CancellationTokenSource cts =
            new();

        try
        {
            List<Models.Order> orders =
                await reader.ReadOrdersAsync(
                    cts.Token
                );

            foreach (Models.Order order in orders)
            {
                await worker.ProcessAsync(
                    order,
                    cts.Token
                );
            }
        }
        catch (OperationCanceledException)
        {
            Console.WriteLine(
                "Order processing cancelled."
            );
        }

        Console.WriteLine(
            "Order processing finished."
        );
    }

    private static OrderRepository CreateRepository()
    {
        return new OrderRepository(
            DatabaseConfig.ConnectionString
        );
    }
}