public class WeatherService
{
    // HttpClient is used to communicate with
    // the external weather API.
    //
    // readonly means the reference is assigned once
    // and then reused.
    private readonly HttpClient _httpClient;


    // HttpClient is provided through the constructor.
    //
    // This is dependency injection.
    //
    // WeatherService does not create its own HttpClient.
    // The caller provides it.
    public WeatherService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }


    // Retrieves weather data asynchronously.
    //
    // Task<string> means this method will eventually
    // return a string containing the HTTP response.
    public async Task<string> GetWeatherAsync(
        CancellationToken cancellationToken)
    {
        // Shows when the weather request starts.
        Console.WriteLine(
            "Getting weather..."
        );


        // Send an HTTP GET request asynchronously.
        //
        // GetStringAsync() waits for the HTTP response
        // without blocking the thread.
        //
        // The CancellationToken allows the request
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
        // await _weather.GetWeatherAsync(...)
        return response;
    }
}