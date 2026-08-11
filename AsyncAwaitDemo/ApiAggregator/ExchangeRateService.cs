public class ExchangeRateService
{
    // HttpClient is used to communicate with
    // the external exchange-rate API.
    //
    // readonly means we assign it once and then
    // reuse the same HttpClient instance.
    private readonly HttpClient _httpClient;


    // The HttpClient is provided through the constructor.
    //
    // This is dependency injection.
    //
    // ExchangeRateService does not create its own
    // HttpClient. The caller provides one.
    public ExchangeRateService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }


    // Asynchronously gets the exchange-rate data.
    //
    // Task<string> means the method will eventually
    // return a string.
    public async Task<string> GetExchangeRateAsync(
        CancellationToken cancellationToken)
    {
        // Display a message so we can see when
        // the operation starts.
        Console.WriteLine(
            "Getting exchange rate..."
        );


        // Send an HTTP GET request asynchronously.
        //
        // IMPORTANT:
        // We use await because we need the HTTP response
        // before we can return it.
        //
        // GetStringAsync() does not block the thread
        // while waiting for the HTTP response.
        //
        // cancellationToken allows the request to be
        // cancelled if cancellation is requested.
        string response =
            await _httpClient.GetStringAsync(
                "https://example.com",
                cancellationToken
            );


        // Return the response to the caller.
        //
        // The ApiAggregator receives this result through:
        //
        // await _exchange.GetExchangeRateAsync(...)
        return response;
    }
}