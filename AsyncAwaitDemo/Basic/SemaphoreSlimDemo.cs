public static class SemaphoreSlimDemo
{
    public static async Task RunAsync()
    {
        using SemaphoreSlim semaphore = new(3);

        await ProcessJobsAsync(semaphore);

        Console.WriteLine("All jobs completed.");
    }

    private static async Task ProcessJobsAsync(
        SemaphoreSlim semaphore)
    {
        List<Task> tasks = [];

        for (int i = 1; i <= 10; i++)
        {
            int jobNumber = i;

            tasks.Add(
                ProcessJobAsync(jobNumber, semaphore)
            );
        }

        await Task.WhenAll(tasks);
    }

    private static async Task ProcessJobAsync(
        int jobNumber,
        SemaphoreSlim semaphore)
    {
        await semaphore.WaitAsync();

        try
        {
            Console.WriteLine(
                $"Job {jobNumber} started."
            );

            await Task.Delay(2000);

            Console.WriteLine(
                $"Job {jobNumber} completed."
            );
        }
        finally
        {
            semaphore.Release();
        }
    }
}