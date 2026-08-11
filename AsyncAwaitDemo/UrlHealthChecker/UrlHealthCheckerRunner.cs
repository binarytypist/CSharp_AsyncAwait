// Static runner used to execute the health-check demo.
public static class UrlHealthCheckerRunner
{
    // Main method used by Program.cs.
    //
    // Program.cs only needs:
    //
    // await UrlHealthCheckerRunner.RunAsync();
    public static async Task RunAsync()
    {
        // Create one HttpClient.
        //
        // We will share this HttpClient with
        // the health-check service.
        using HttpClient httpClient = new();


        // Create the health-check service.
        //
        // Pass HttpClient through the constructor.
        UrlHealthCheckerService checker =
            new(httpClient);


        // List of URLs that we want to check.
        List<string> urls =
        [
            "https://example.com",
            "https://google.com",
            "https://github.com",
            "https://microsoft.com"
        ];


        // Create a CancellationTokenSource.
        //
        // The operation will automatically request
        // cancellation after 10 seconds.
        using CancellationTokenSource cts =
            new(TimeSpan.FromSeconds(10));


        try
        {
            // Create an empty list that will contain
            // all asynchronous health-check operations.
            //
            // Each task eventually produces
            // a HealthCheckResult.
            List<Task<HealthCheckResult>> tasks = [];


            // Go through every URL.
            foreach (string url in urls)
            {
                // Start checking the URL.
                //
                // IMPORTANT:
                //
                // We don't use await here.
                //
                // Therefore, we start the operation
                // and immediately continue to the
                // next URL.
                tasks.Add(
                    checker.CheckAsync(
                        url,
                        cts.Token
                    )
                );
            }


            // Wait asynchronously until ALL URL
            // health checks have completed.
            //
            // Task.WhenAll combines:
            //
            // Task<HealthCheckResult>
            // Task<HealthCheckResult>
            // Task<HealthCheckResult>
            //
            // into:
            //
            // Task<HealthCheckResult[]>
            HealthCheckResult[] results =
                await Task.WhenAll(tasks);


            // Print an empty line to make the
            // console output easier to read.
            Console.WriteLine();


            // Print a heading.
            Console.WriteLine(
                "===== HEALTH CHECK RESULTS ====="
            );


            // Go through all completed results.
            foreach (HealthCheckResult result in results)
            {
                // Display the basic health information.
                Console.WriteLine(
                    $"{result.Url} | " +
                    $"Healthy: {result.IsHealthy} | " +
                    $"Status: {result.StatusCode} | " +
                    $"Time: {result.ResponseTimeMs} ms"
                );


                // Check whether an error occurred.
                //
                // Error will normally be null when
                // the request succeeded.
                if (result.Error != null)
                {
                    // Display the error message.
                    Console.WriteLine(
                        $"Error: {result.Error}"
                    );
                }
            }
        }


        // Catch cancellation separately.
        //
        // This could happen because our 10-second
        // timeout was reached.
        catch (OperationCanceledException)
        {
            Console.WriteLine(
                "Health check operation cancelled."
            );
        }
    }
}