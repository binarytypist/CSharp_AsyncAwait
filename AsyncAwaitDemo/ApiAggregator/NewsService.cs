public class NewsService
{
    // HttpClient is responsible for making the HTTP request
    // to the external news API.
    //
    // readonly means the reference is assigned once
    // and then reused.
    private readonly HttpClient _httpClient;


    // Receive HttpClient through the constructor.
    //
    // This is dependency injection.
    //
    // The NewsService does not create its own HttpClient.
    // The caller provides it.
    public NewsService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }


    // Asynchronously retrieves news data.
    //
    // Task<string> means:
    // "This method will eventually return a string."
    public async Task<string> GetNewsAsync(
        CancellationToken cancellationToken)
    {
        // Shows when the news request starts.
        Console.WriteLine(
            "Getting news..."
        );


        // Make the HTTP GET request asynchronously.
        //
        // GetStringAsync() waits for the HTTP response
        // without blocking the current thread.
        //
        // cancellationToken allows the HTTP request
        // to be cancelled if cancellation is requested.
        string response =
            await _httpClient.GetStringAsync(
                "https://example.com",
                cancellationToken
            );


        // Return the HTTP response to the caller.
        //
        // ApiAggregator receives this result through:
        //
        // await _news.GetNewsAsync(...)
        return response;
    }
}