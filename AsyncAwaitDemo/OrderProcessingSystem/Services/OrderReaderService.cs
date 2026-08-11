using OrderProcessingSystem.Data;
using OrderProcessingSystem.Models;

namespace OrderProcessingSystem.Services;

public class OrderReaderService
{
    private readonly OrderRepository _repository;

    public OrderReaderService(
        OrderRepository repository)
    {
        _repository = repository;
    }

    public async Task<List<Order>> ReadOrdersAsync(
        CancellationToken cancellationToken)
    {
        return await _repository.GetPendingOrdersAsync(
            cancellationToken
        );
    }
}