using CustomerSyncProcessor.Configuration;
using CustomerSyncProcessor.Data;
using CustomerSyncProcessor.Services;

namespace CustomerSyncProcessor.Runner;

public static class CustomerSyncRunner
{
    // Starts the complete customer synchronization workflow.
    //
    // The workflow includes:
    // PostgreSQL → batch reading → API synchronization
    // → database update → next batch.
    public static async Task RunAsync()
    {
        CustomerRepository repository =
            CreateRepository();

        using HttpClient httpClient = new();

        CustomerApiService apiService =
            CreateApiService(httpClient);

        CustomerSyncService syncService =
            CreateSyncService(
                repository,
                apiService
            );

        using CancellationTokenSource cts = new();

        try
        {
            await syncService.RunAsync(
                batchSize: 100,
                cts.Token
            );
        }
        catch (OperationCanceledException)
        {
            Console.WriteLine(
                "Synchronization cancelled."
            );
        }

        Console.WriteLine(
            "Synchronization finished."
        );
    }

    private static CustomerRepository CreateRepository()
    {
        return new CustomerRepository(
            DatabaseConfig.ConnectionString
        );
    }

    private static CustomerApiService CreateApiService(
        HttpClient httpClient)
    {
        return new CustomerApiService(
            httpClient
        );
    }

    private static CustomerSyncService CreateSyncService(
        CustomerRepository repository,
        CustomerApiService apiService)
    {
        return new CustomerSyncService(
            repository,
            apiService,
            maxConcurrency: 5
        );
    }
}