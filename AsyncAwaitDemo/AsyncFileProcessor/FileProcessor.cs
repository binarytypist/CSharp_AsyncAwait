public class FileProcessor
{
    // Controls how many jobs are allowed to run at the same time.
    //
    // Example:
    // SemaphoreSlim(3)
    // → maximum 3 jobs can enter the processing section simultaneously.
    private readonly SemaphoreSlim _semaphore;


    // Services responsible for individual operations.
    private readonly FileDownloader _downloader;
    private readonly FileProcessorService _processor;
    private readonly FileStorage _storage;


    // Constructor.
    //
    // maxConcurrency determines how many jobs
    // are allowed to run concurrently.
    public FileProcessor(int maxConcurrency)
    {
        _semaphore = new SemaphoreSlim(maxConcurrency);

        // Create the services used by this processor.
        _downloader = new FileDownloader();
        _processor = new FileProcessorService();
        _storage = new FileStorage();
    }


    // Processes ALL files.
    //
    // This method creates a Task for every job and then
    // waits for all of them using Task.WhenAll().
    public async Task ProcessAllAsync(
        List<FileJob> jobs,
        CancellationToken cancellationToken)
    {
        // Stores the asynchronous operations for all jobs.
        List<Task<FileResult>> tasks = [];


        // Start processing every job.
        foreach (FileJob job in jobs)
        {
            // ProcessJobAsync() returns immediately with a Task.
            //
            // We do NOT await here.
            //
            // This allows all jobs to be started concurrently.
            tasks.Add(
                ProcessJobAsync(
                    job,
                    cancellationToken
                )
            );
        }


        // Wait until ALL jobs have completed.
        //
        // Task.WhenAll() combines:
        //
        // Task<FileResult>
        // Task<FileResult>
        // Task<FileResult>
        //
        // into:
        //
        // Task<FileResult[]>
        //
        // await waits asynchronously for all jobs.
        FileResult[] results =
            await Task.WhenAll(tasks);


        // This executes after every job has completed.
        foreach (FileResult result in results)
        {
            Console.WriteLine(
                $"{result.FileName} → {result.Status}"
            );
        }
    }


    // Processes ONE file.
    //
    // Task<FileResult> means:
    //
    // "This asynchronous operation will eventually
    // return a FileResult."
    private async Task<FileResult> ProcessJobAsync(
        FileJob job,
        CancellationToken cancellationToken)
    {
        // Wait for an available SemaphoreSlim slot.
        //
        // If maxConcurrency = 3 and three jobs are already
        // running, this job waits here until one slot is released.
        //
        // CancellationToken allows this waiting operation
        // to be cancelled.
        await _semaphore.WaitAsync(
            cancellationToken
        );


        try
        {
            Console.WriteLine(
                $"{job.FileName} started."
            );


            // ─────────────────────────────────────────
            // 1. DOWNLOAD
            // ─────────────────────────────────────────
            //
            // Start an asynchronous download.
            //
            // The next step cannot start until the download
            // has completed because ProcessAsync needs
            // the downloaded content.
            string content =
                await _downloader.DownloadAsync(
                    job.FileName,
                    cancellationToken
                );


            // ─────────────────────────────────────────
            // 2. PROCESS
            // ─────────────────────────────────────────
            //
            // This operation depends on the result
            // of the previous operation.
            //
            // Download
            //    ↓
            // content
            //    ↓
            // Process
            string processedContent =
                await _processor.ProcessAsync(
                    content,
                    cancellationToken
                );


            // ─────────────────────────────────────────
            // 3. SAVE
            // ─────────────────────────────────────────
            //
            // This operation depends on processedContent.
            //
            // Download
            //    ↓
            // Process
            //    ↓
            // Save
            await _storage.SaveAsync(
                job.FileName,
                processedContent,
                cancellationToken
            );


            Console.WriteLine(
                $"{job.FileName} completed."
            );


            // Return the result of this job.
            return new FileResult(
                job.FileName,
                "SUCCESS"
            );
        }
        finally
        {
            // VERY IMPORTANT:
            //
            // Release the SemaphoreSlim slot when the job
            // finishes.
            //
            // The finally block guarantees that the slot
            // is released even if an exception occurs.
            //
            // Without Release(), other jobs could remain
            // waiting forever.
            _semaphore.Release();
        }
    }
}