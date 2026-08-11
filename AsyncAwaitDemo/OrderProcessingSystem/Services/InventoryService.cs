using OrderProcessingSystem.Models;

namespace OrderProcessingSystem.Services;

public class InventoryService
{
    private readonly HttpClient _httpClient;

    public InventoryService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<bool> ReserveAsync(
        Order order,
        CancellationToken cancellationToken)
    {
        Console.WriteLine(
            $"Reserving inventory for order {order.Id}..."
        );

        HttpResponseMessage response =
            await _httpClient.GetAsync(
                "https://jsonplaceholder.typicode.com/posts/2",
                cancellationToken
            );

        return response.IsSuccessStatusCode;
    }
}