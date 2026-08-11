public class OrderService
{
    // HttpClient is used to send HTTP requests
    // to the external order API.
    //
    // readonly means the reference is assigned once
    // and then reused.
    private readonly HttpClient _httpClient;


    // HttpClient is provided through the constructor.
    //
    // This is dependency injection.
    //
    // OrderService does not create the HttpClient itself.
    // The caller provides it.
    public OrderService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }


    // Retrieves order information asynchronously.
    //
    // Task<string> means this method will eventually
    // return a string containing the HTTP response.
    //
    // CancellationToken allows the operation to be
    // cancelled while it is running.
    public async Task<string> GetOrderAsync(
        CancellationToken cancellationToken)
    {
        // Shows when the order request starts.
        Console.WriteLine(
            "Getting order..."
        );


        // Send an HTTP GET request asynchronously.
        //
        // GetStringAsync() waits asynchronously for
        // the server response.
        //
        // The current thread is not blocked while
        // waiting for network I/O.
        //
        // cancellationToken allows the HTTP request
        // to be cancelled.
        string response =
            await _httpClient.GetStringAsync(
                "https://jsonplaceholder.typicode.com/posts/1",
                cancellationToken
            );


        // Return the HTTP response to the caller.
        //
        // OrderAggregator receives the result through:
        //
        // await _order.GetOrderAsync(...)
        return response;
    }
}