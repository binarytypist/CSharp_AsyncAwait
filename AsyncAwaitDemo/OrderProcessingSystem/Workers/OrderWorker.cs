using OrderProcessingSystem.Models;
using OrderProcessingSystem.Services;

namespace OrderProcessingSystem.Workers;

public class OrderWorker
{
    private readonly OrderProcessor _processor;

    public OrderWorker(OrderProcessor processor)
    {
        _processor = processor;
    }

    public async Task ProcessAsync(
        Order order,
        CancellationToken cancellationToken)
    {
        OrderResult result =
            await _processor.ProcessAsync(
                order,
                cancellationToken
            );

        Console.WriteLine(
            $"Order {result.OrderId}: {result.Message}"
        );
    }
}