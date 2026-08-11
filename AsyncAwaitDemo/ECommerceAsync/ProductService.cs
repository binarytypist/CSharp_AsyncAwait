public class ProductService
{
    // HttpClient is used to communicate with
    // the external product API.
    //
    // readonly means the reference is assigned once
    // in the constructor and then reused.
    private readonly HttpClient _httpClient;


    // HttpClient is passed into the service through
    // the constructor.
    //
    // This is dependency injection.
    //
    // The ProductService does not create the HttpClient
    // itself. The caller provides it.
    public ProductService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }


    // Gets product information asynchronously.
    //
    // Task<string> means:
    //
    // "This method will eventually return a string."
    //
    // The string will contain the response returned
    // by the HTTP API.
    public async Task<string> GetProductAsync(
        CancellationToken cancellationToken)
    {
        // Shows when the product request starts.
        Console.WriteLine(
            "Getting product..."
        );


        // Send an HTTP GET request asynchronously.
        //
        // GetStringAsync() sends the request and
        // waits asynchronously for the response.
        //
        // It does NOT block the thread while waiting
        // for the network response.
        //
        // The CancellationToken allows the request
        // to be cancelled if cancellation is requested.
        string response =
            await _httpClient.GetStringAsync(
                "https://jsonplaceholder.typicode.com/posts/2",
                cancellationToken
            );


        // Return the response to the caller.
        //
        // OrderAggregator receives this result through:
        //
        // await _product.GetProductAsync(...)
        return response;
    }
}