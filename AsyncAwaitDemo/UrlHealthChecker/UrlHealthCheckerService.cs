// Service responsible for checking the health of a URL.
public class UrlHealthCheckerService
{
    // HttpClient is used to communicate with
    // the remote server.
    //
    // readonly means we assign it once and then
    // reuse the same HttpClient instance.
    private readonly HttpClient _httpClient;


    // Constructor.
    //
    // HttpClient is provided from outside the class.
    //
    // This is dependency injection.
    public UrlHealthCheckerService(
        HttpClient httpClient)
    {
        // Store the provided HttpClient in our
        // private field so other methods can use it.
        _httpClient = httpClient;
    }


    // Check one URL asynchronously.
    //
    // Task<HealthCheckResult> means:
    //
    // "This method will eventually produce
    // a HealthCheckResult."
    //
    // CancellationToken allows the operation
    // to be cancelled.
    public async Task<HealthCheckResult> CheckAsync(
        string url,
        CancellationToken cancellationToken)
    {
        // Show which URL we are currently checking.
        Console.WriteLine(
            $"Checking {url}..."
        );


        // Create a Stopwatch so we can measure
        // how long the HTTP request takes.
        var stopwatch =
            System.Diagnostics.Stopwatch.StartNew();


        try
        {
            // Send an HTTP GET request asynchronously.
            //
            // GetAsync() returns a Task.
            //
            // await waits asynchronously for the
            // server response.
            //
            // cancellationToken allows the request
            // to be cancelled.
            HttpResponseMessage response =
                await _httpClient.GetAsync(
                    url,
                    cancellationToken
                );


            // Stop measuring the request time
            // once the HTTP response has arrived.
            stopwatch.Stop();


            // Create and return the successful result.
            return new HealthCheckResult(

                // Store the URL that was checked.
                url,

                // IsSuccessStatusCode is true for
                // successful HTTP status codes such
                // as 200, 201, 204, etc.
                response.IsSuccessStatusCode,

                // Convert HttpStatusCode enum
                // to an integer.
                //
                // Example:
                // OK       → 200
                // NotFound → 404
                // ServerError → 500
                (int)response.StatusCode,

                // Store how many milliseconds the
                // request took.
                stopwatch.ElapsedMilliseconds,

                // No error occurred.
                null
            );
        }


        // This exception is thrown when cancellation
        // is requested.
        catch (OperationCanceledException)
        {
            // Stop the stopwatch before leaving
            // the method.
            stopwatch.Stop();


            // Do not convert cancellation into a normal
            // failed health check.
            //
            // Re-throw the cancellation exception so
            // the caller knows the operation was cancelled.
            throw;
        }


        // Catch other unexpected exceptions.
        //
        // Examples:
        //
        // - DNS failure
        // - connection failure
        // - invalid URL
        // - network failure
        catch (Exception ex)
        {
            // Stop measuring the request time.
            stopwatch.Stop();


            // Return a failed health-check result.
            return new HealthCheckResult(

                // URL that failed.
                url,

                // The URL is not healthy.
                false,

                // We don't have an HTTP status code
                // because the request failed before
                // receiving a response.
                null,

                // How long we waited before failure.
                stopwatch.ElapsedMilliseconds,

                // Store the exception message.
                ex.Message
            );
        }
    }
}