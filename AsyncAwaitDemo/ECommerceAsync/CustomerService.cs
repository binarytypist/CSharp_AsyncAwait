public class CustomerService
{
    // HttpClient is used to communicate with
    // the external customer API.
    //
    // readonly means the reference is assigned once
    // and then reused.
    private readonly HttpClient _httpClient;


    // Receive HttpClient through the constructor.
    //
    // This is dependency injection.
    //
    // CustomerService does not create its own
    // HttpClient. The caller provides it.
    public CustomerService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }


    // Retrieves customer information asynchronously.
    //
    // Task<string> means:
    //
    // "This method will eventually return a string."
    //
    // The string will contain the response
    // returned by the API.
    public async Task<string> GetCustomerAsync(
        CancellationToken cancellationToken)
    {
        // Shows when the customer request starts.
        Console.WriteLine(
            "Getting customer..."
        );


        // Send an HTTP GET request asynchronously.
        //
        // GetStringAsync() sends the request and
        // waits asynchronously for the server response.
        //
        // The thread is not blocked while waiting
        // for network I/O.
        //
        // cancellationToken allows the request
        // to be cancelled if cancellation is requested.
        string response =
            await _httpClient.GetStringAsync(
                "https://jsonplaceholder.typicode.com/users/1",
                cancellationToken
            );


        // Return the response to the caller.
        //
        // OrderAggregator receives this result through:
        //
        // await _customer.GetCustomerAsync(...)
        return response;
    }
}