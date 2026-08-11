using CustomerSyncProcessor.Runner;
using OrderProcessingSystem.Runner;
internal class Program
{
    private static async Task Main(string[] args)
    {
        // Main entry point of the application.
        //
        // Because Main is async, we can use await directly.
        //
        // This project contains practical
        // async/await examples.
        Console.WriteLine("Async/Await Learning");


        // ============================================================
        // 1. Task.WhenAll
        // ============================================================
        //
        // Demonstrates how to start multiple independent
        // asynchronous operations and wait for all of them.
        //
        // Example:
        //
        // Database Backup ─────┐
        // Send Emails ─────────┼──→ Task.WhenAll()
        // Generate Report ─────┘
        //
        // Useful when independent operations can
        // run concurrently.
        await TaskWhenAllDemo.RunAsync();


        // ============================================================
        // 2. CancellationToken
        // ============================================================
        //
        // Demonstrates how to cancel an asynchronous operation.
        //
        // Start processing
        //       ↓
        // Cancellation requested
        //       ↓
        // Operation stops
        //
        // Useful for HTTP requests, background jobs,
        // file processing and long-running operations.
        await CancellationTokenDemo.RunAsync();


        // ============================================================
        // 3. SemaphoreSlim
        // ============================================================
        //
        // Demonstrates how to limit concurrency.
        //
        // Example:
        //
        // 10 jobs
        //    ↓
        // SemaphoreSlim(3)
        //    ↓
        // Maximum 3 jobs at a time.
        //
        // Useful for protecting APIs, databases,
        // file systems and external services.
        await SemaphoreSlimDemo.RunAsync();


        // ============================================================
        // 4. File Processing
        // ============================================================
        //
        // Demonstrates a realistic asynchronous workflow.
        //
        // Download
        //    ↓
        // Process
        //    ↓
        // Save
        //
        // Combines:
        // - async/await
        // - Task.WhenAll
        // - CancellationToken
        // - SemaphoreSlim
        // - service classes
        await FileProcessorDemo.RunAsync();


        // ============================================================
        // 5. Order Dashboard / API Aggregation
        // ============================================================
        //
        // Demonstrates calling multiple independent
        // HTTP services concurrently.
        //
        // Example:
        //
        // Customer ──────┐
        // Order ─────────┼──→ Task.WhenAll()
        // Product ───────┘
        //                      ↓
        //                OrderDashboard
        //
        // This is a practical pattern for .NET
        // backend applications.
        await OrderRunner.RunAsync();

        // 6. URL Health Checker
        //
        // Checks multiple URLs concurrently.
        //
        // Internally this demonstrates:
        //
        // - async/await
        // - Task.WhenAll
        // - HttpClient
        // - CancellationToken
        // - timeout
        // - exception handling
        // - records
        // - dependency injection
        await UrlHealthCheckerRunner.RunAsync();


        Console.WriteLine(
            "Customer Sync Processor"
        );

        await CustomerSyncRunner.RunAsync();


        await OrderProcessingRunner.RunAsync();

        Console.WriteLine();
        Console.WriteLine(
            "Application finished."
        );

        // All demonstrations have completed.
        Console.WriteLine();
        Console.WriteLine(
            "All async/await demos completed."
        );
    }
}