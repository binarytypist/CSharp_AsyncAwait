public static class CancellationTokenDemo
{
    public static async Task RunAsync()
    {
        // Creates a CancellationTokenSource.
        // We use it to request cancellation of running jobs.
        using CancellationTokenSource cts = new();

        // List of jobs we want to process.
        List<string> jobs =
        [
            "Database Backup",
            "Send Emails",
            "Generate Report",
            "Process Data",
            "Upload Files"
        ];

        try
        {
            // List that will contain all asynchronous jobs.
            List<Task<string>> tasks = [];

            // Start every job.
            foreach (string job in jobs)
            {
                // ProcessJobAsync() starts the asynchronous operation.
                //
                // We don't await here because we want
                // all jobs to start concurrently.
                tasks.Add(
                    ProcessJobAsync(job, cts.Token)
                );
            }

            // Wait until ALL jobs have completed.
            //
            // Task.WhenAll() combines all Tasks into
            // one Task.
            string[] results = await Task.WhenAll(tasks);

            // This executes after all jobs are completed.
            foreach (string result in results)
            {
                Console.WriteLine(result);
            }
        }
        catch (OperationCanceledException)
        {
            // Executes when a cancellation request occurs.
            Console.WriteLine("Jobs were cancelled.");
        }
        catch (Exception ex)
        {
            // Handles other exceptions.
            Console.WriteLine($"Error: {ex.Message}");
        }

        Console.WriteLine("Program finished.");
    }


    private static async Task<string> ProcessJobAsync(
        string jobName,
        CancellationToken cancellationToken)
    {
        Console.WriteLine($"{jobName} started.");

        // Simulate 5 seconds of asynchronous work.
        //
        // Passing cancellationToken allows this operation
        // to stop when cancellation is requested.
        await Task.Delay(5000, cancellationToken);

        Console.WriteLine($"{jobName} completed.");

        // Return the result of the job.
        return $"{jobName} completed successfully.";
    }
}