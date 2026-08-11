public static class TaskWhenAllDemo
{
    // This is the method that Program.cs will call.
    // It is async because we are using await inside it.
    public static async Task RunAsync()
    {
        // Create a list that will hold multiple asynchronous operations.
        //
        // Each ProcessJobAsync() call immediately starts the job
        // and returns a Task<string>.
        //
        // We are NOT awaiting them individually here.
        // Therefore, all three jobs can run concurrently.
        List<Task<string>> tasks =
        new List<Task<string>>
        {
            ProcessJobAsync("Database Backup", 3000),
            ProcessJobAsync("Send Emails", 2000),
            ProcessJobAsync("Generate Report", 4000)
        };

        // Task.WhenAll() takes all the Tasks and combines them
        // into one Task.
        //
        // It completes ONLY when ALL three jobs have completed.
        //
        // Because each task returns string:
        //
        // Task<string>
        // Task<string>
        // Task<string>
        //       ↓
        // Task<string[]>
        //
        // await waits for that combined Task to complete.
        string[] results = await Task.WhenAll(tasks);


        // This code runs only AFTER all three jobs are finished.
        //
        // results contains the return values from all jobs.
        foreach (string result in results)
        {
            Console.WriteLine(result);
        }
    }


    // This method represents one asynchronous job.
    //
    // jobName = name of the job
    // delay   = how long the simulated job takes
    //
    // Task<string> means:
    // "This asynchronous operation will eventually return a string."
    private static async Task<string> ProcessJobAsync(
        string jobName,
        int delay)
    {
        // Runs immediately when the job starts.
        Console.WriteLine($"{jobName} started.");


        // Simulate asynchronous work.
        //
        // For example:
        // Database call
        // HTTP request
        // File operation
        // API request
        //
        // The current thread does not need to block
        // while waiting for the delay.
        await Task.Delay(delay);


        // This executes when the asynchronous operation finishes.
        Console.WriteLine($"{jobName} completed.");


        // Complete the Task and return a string result.
        return $"{jobName} successful";
    }
}