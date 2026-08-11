using OrderProcessingSystem.Data;
using OrderProcessingSystem.Models;

namespace OrderProcessingSystem.Services;

public class OrderProcessor
{
    private readonly PaymentService _payment;
    private readonly InventoryService _inventory;
    private readonly OrderRepository _repository;

    public OrderProcessor(
        PaymentService payment,
        InventoryService inventory,
        OrderRepository repository)
    {
        _payment = payment;
        _inventory = inventory;
        _repository = repository;
    }

    public async Task<OrderResult> ProcessAsync(
        Order order,
        CancellationToken cancellationToken)
    {
        PaymentResult paymentResult =
            await _payment.ProcessPaymentAsync(
                order,
                cancellationToken
            );

        if (!paymentResult.Success)
        {
            return new OrderResult(
                order.Id,
                false,
                paymentResult.Message
            );
        }

        bool inventoryReserved =
            await _inventory.ReserveAsync(
                order,
                cancellationToken
            );

        if (!inventoryReserved)
        {
            return new OrderResult(
                order.Id,
                false,
                "Inventory reservation failed."
            );
        }

        await _repository.MarkAsCompletedAsync(
            order.Id,
            cancellationToken
        );

        return new OrderResult(
            order.Id,
            true,
            "Order completed successfully."
        );
    }
}