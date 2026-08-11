using CustomerSyncProcessor.Models;

namespace CustomerSyncProcessor.Services;

public class CustomerApiService
{
    // HttpClient is used to communicate with the external API.
    private readonly HttpClient _httpClient;

    // HttpClient is injected through the constructor.
    public CustomerApiService(
        HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    // Synchronizes one customer with the external API.
    public async Task<SyncResult> SyncCustomerAsync(
        Customer customer,
        CancellationToken cancellationToken)
    {
        try
        {
            Console.WriteLine(
                $"Syncing customer {customer.Id}..."
            );

            // Builds the API endpoint dynamically using the customer's ID.
            //
            // Example:
            // customer.Id = 5
            //
            // Result:
            // https://jsonplaceholder.typicode.com/users/5
            //
            // The $ enables string interpolation,
            // so {customer.Id} is replaced with its actual value.
            string url =
                $"https://jsonplaceholder.typicode.com/users/{customer.Id}";

            // Sends an asynchronous HTTP GET request.
            //
            // await waits for the network response
            // without blocking the thread.
            //
            // cancellationToken allows the request to be cancelled.
            HttpResponseMessage response =
                await _httpClient.GetAsync(
                    url,
                    cancellationToken
                );

            // Check whether the API returned a successful
            // HTTP status code.
            if (!response.IsSuccessStatusCode)
            {
                return new SyncResult(
                    customer.Id,
                    false,
                    $"API returned {(int)response.StatusCode}"
                );
            }

            // API request was successful.
            return new SyncResult(
                customer.Id,
                true,
                "Successfully synchronized"
            );
        }
        catch (Exception ex)
        {
            // Convert an unexpected error into a failed
            // synchronization result.
            return new SyncResult(
                customer.Id,
                false,
                ex.Message
            );
        }
    }
}