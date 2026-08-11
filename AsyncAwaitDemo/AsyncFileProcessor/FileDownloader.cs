public class FileDownloader
{
    // HttpClient is used to make HTTP requests.
    //
    // It is readonly because we create it once
    // and reuse the same instance.
    private readonly HttpClient _httpClient = new();


    // Downloads data asynchronously and returns it as a string.
    //
    // Task<string> means:
    // "This method will eventually return a string."
    public async Task<string> DownloadAsync(
        string fileName,
        CancellationToken cancellationToken)
    {
        Console.WriteLine(
            $"Downloading {fileName}..."
        );


        // Send an HTTP GET request asynchronously.
        //
        // GetStringAsync() performs I/O asynchronously.
        //
        // We use await because we need the downloaded
        // content before continuing.
        //
        // cancellationToken allows the HTTP request
        // to be cancelled if cancellation is requested.
        string content =
            await _httpClient.GetStringAsync(
                "https://example.com",
                cancellationToken
            );


        // Return the downloaded content to the caller.
        //
        // The caller receives this through:
        //
        // string content = await DownloadAsync(...);
        return content;
    }
}