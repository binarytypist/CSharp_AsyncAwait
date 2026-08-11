using OrderProcessingSystem.Models;

namespace OrderProcessingSystem.Services;

public class PaymentService
{
    private readonly HttpClient _httpClient;

    public PaymentService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<PaymentResult> ProcessPaymentAsync(
        Order order,
        CancellationToken cancellationToken)
    {
        Console.WriteLine(
            $"Processing payment for order {order.Id}..."
        );

        HttpResponseMessage response =
            await _httpClient.GetAsync(
                "https://jsonplaceholder.typicode.com/posts/1",
                cancellationToken
            );

        if (!response.IsSuccessStatusCode)
        {
            return new PaymentResult(
                false,
                "Payment service failed."
            );
        }

        return new PaymentResult(
            true,
            "Payment successful."
        );
    }
}