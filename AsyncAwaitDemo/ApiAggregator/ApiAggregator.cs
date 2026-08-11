public class ApiAggregator
{
    // References to the three services that provide
    // the data we need for our dashboard.
    private readonly WeatherService _weather;
    private readonly ExchangeRateService _exchange;
    private readonly NewsService _news;


    // Constructor receives the required services.
    //
    // This is dependency injection:
    // ApiAggregator does not create these services itself.
    // Instead, they are provided from outside.
    public ApiAggregator(
        WeatherService weather,
        ExchangeRateService exchange,
        NewsService news)
    {
        _weather = weather;
        _exchange = exchange;
        _news = news;
    }


    // Gets all dashboard information asynchronously.
    //
    // Task<DashboardResult> means:
    //
    // "This method will eventually return
    // a DashboardResult."
    public async Task<DashboardResult> GetDashboardAsync(
        CancellationToken cancellationToken)
    {
        // Start the weather request.
        //
        // IMPORTANT:
        // We don't await it immediately.
        //
        // The HTTP request starts and returns a Task
        // representing the operation.
        Task<string> weatherTask =
            _weather.GetWeatherAsync(
                cancellationToken
            );


        // Start the exchange-rate request.
        //
        // Again, we don't await yet.
        //
        // Now weather and exchange requests
        // can run concurrently.
        Task<string> exchangeTask =
            _exchange.GetExchangeRateAsync(
                cancellationToken
            );


        // Start the news request.
        //
        // Now all three operations have been started.
        Task<string> newsTask =
            _news.GetNewsAsync(
                cancellationToken
            );


        // Wait asynchronously until ALL three
        // operations have completed.
        //
        // Task.WhenAll() does not create three new
        // operations. It creates one Task that represents
        // completion of all three existing Tasks.
        //
        // Conceptually:
        //
        // weatherTask  ──┐
        // exchangeTask ──┼──> Task.WhenAll()
        // newsTask     ──┘
        //
        // The method continues only after all three
        // requests have finished.
        await Task.WhenAll(
            weatherTask,
            exchangeTask,
            newsTask
        );


        // At this point ALL three tasks are complete.
        //
        // Awaiting them here retrieves their results.
        //
        // weatherTask  → string
        // exchangeTask → string
        // newsTask     → string
        //
        // These three results are combined into
        // one DashboardResult object.
        return new DashboardResult(
            await weatherTask,
            await exchangeTask,
            await newsTask
        );
    }
}