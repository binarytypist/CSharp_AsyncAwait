public static class ApiAggregatorRunner
{
    // Entry point for running this particular demo.
    //
    // Program.cs only needs to call:
    //
    // await ApiAggregatorRunner.RunAsync();
    public static async Task RunAsync()
    {
        // Create one HttpClient instance.
        //
        // The same HttpClient is shared by the different
        // services because they all need to make HTTP requests.
        using HttpClient httpClient = new();


        // Create the WeatherService.
        //
        // Pass the HttpClient to the service so it can
        // make HTTP requests.
        WeatherService weather =
            new(httpClient);


        // Create the ExchangeRateService.
        //
        // It uses the same HttpClient instance.
        ExchangeRateService exchange =
            new(httpClient);


        // Create the NewsService.
        //
        // Again, the same HttpClient is reused.
        NewsService news =
            new(httpClient);


        // Create the ApiAggregator.
        //
        // The aggregator receives all three services.
        //
        // This is dependency injection:
        //
        // ApiAggregator
        //       WeatherService
        //       ExchangeRateService
        //       NewsService
        ApiAggregator aggregator =
            new(
                weather,
                exchange,
                news
            );


        // Create a CancellationTokenSource with
        // an automatic 10-second timeout.
        //
        // After 10 seconds:
        //
        // cts.Cancel()
        //
        // is triggered automatically.
        //
        // The cancellation token is then passed through
        // the entire async operation.
        using CancellationTokenSource cts =
            new(TimeSpan.FromSeconds(10));


        try
        {
            // Start the dashboard operation.
            //
            // The cancellation token is passed to
            // ApiAggregator.
            //
            // ApiAggregator passes it to:
            //
            // WeatherService
            // ExchangeRateService
            // NewsService
            //
            // If cancellation happens, the HTTP operations
            // can be cancelled.
            DashboardResult result =
                await aggregator.GetDashboardAsync(
                    cts.Token
                );


            // Display the results after all three
            // asynchronous operations have completed.
            Console.WriteLine(result.Weather);

            Console.WriteLine(result.ExchangeRate);

            Console.WriteLine(result.News);
        }
        catch (OperationCanceledException)
        {
            // If the 10-second cancellation timeout
            // is reached, the asynchronous operation
            // can throw OperationCanceledException.
            Console.WriteLine(
                "Dashboard request cancelled."
            );
        }
    }
}