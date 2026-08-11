public static class FileProcessorDemo
{
    // Main method for this particular async example.
    //
    // Program.cs only needs to call:
    //
    // await FileProcessorDemo.RunAsync();
    public static async Task RunAsync()
    {
        // Creates a CancellationTokenSource.
        //
        // The source is responsible for requesting cancellation.
        // Its Token is passed to the processing operations.
        using CancellationTokenSource cts = new();


        // Create the jobs that we want to process.
        //
        // Each FileJob contains:
        // 1. An Id
        // 2. A FileName
        List<FileJob> jobs =
        [
            new(1, "file-01.txt"),
            new(2, "file-02.txt"),
            new(3, "file-03.txt"),
            new(4, "file-04.txt"),
            new(5, "file-05.txt")
        ];


        // Create the FileProcessor.
        //
        // maxConcurrency: 3 means:
        //
        // Maximum 3 jobs can be processed
        // at the same time.
        FileProcessor processor =
            new(maxConcurrency: 3);


        try
        {
            // Start processing all jobs.
            //
            // cts.Token is passed into the processing pipeline.
            //
            // The token can travel through:
            //
            // FileProcessor
            //      ↓
            // ProcessJobAsync
            //      ↓
            // DownloadAsync
            //      ↓
            // HttpClient
            await processor.ProcessAllAsync(
                jobs,
                cts.Token
            );
        }
        catch (OperationCanceledException)
        {
            // If cancellation is requested and an operation
            // stops because of that cancellation, this block
            // handles the cancellation.
            Console.WriteLine(
                "Processing cancelled."
            );
        }


        // Runs after processing has completed
        // or cancellation has been handled.
        Console.WriteLine("Finished.");
    }
}