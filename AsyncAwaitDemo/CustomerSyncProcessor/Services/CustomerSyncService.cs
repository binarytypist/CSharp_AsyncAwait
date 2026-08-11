using CustomerSyncProcessor.Data;
using CustomerSyncProcessor.Models;

namespace CustomerSyncProcessor.Services;

public class CustomerSyncService
{
    private readonly CustomerRepository _repository;
    private readonly CustomerApiService _apiService;
    private readonly SemaphoreSlim _semaphore;

    public CustomerSyncService(
        CustomerRepository repository,
        CustomerApiService apiService,
        int maxConcurrency)
    {
        _repository = repository;
        _apiService = apiService;

        // Limits how many customers can be synchronized
        // with the external API at the same time.
        _semaphore =
            new SemaphoreSlim(maxConcurrency);
    }

    // Main synchronization workflow:
    //
    // 1. Read customers in batches from PostgreSQL.
    // 2. Process customers concurrently.
    // 3. Wait for the complete batch.
    // 4. Mark successful customers as synchronized.
    // 5. Continue with the next batch.
    public async Task RunAsync(
        int batchSize,
        CancellationToken cancellationToken)
    {
        // ID of the last customer processed.
        // Used for keyset pagination.
        int lastId = 0;

        while (true)
        {
            Console.WriteLine(
                $"Reading customers after ID {lastId}..."
            );

            // Read the next batch from PostgreSQL.
            List<Customer> customers =
                await _repository.GetBatchAsync(
                    lastId,
                    batchSize,
                    cancellationToken
                );

            // No customers means synchronization is complete.
            if (customers.Count == 0)
            {
                break;
            }

            List<Task<SyncResult>> tasks = [];

            // Start processing all customers in this batch.
            //
            // The semaphore inside ProcessCustomerAsync()
            // controls the actual concurrency.
            foreach (Customer customer in customers)
            {
                tasks.Add(
                    ProcessCustomerAsync(
                        customer,
                        cancellationToken
                    )
                );
            }

            // Wait until every customer in the current
            // batch has finished processing.
            SyncResult[] results =
                await Task.WhenAll(tasks);

            foreach (SyncResult result in results)
            {
                Console.WriteLine(
                    $"Customer {result.CustomerId}: " +
                    $"{result.Message}"
                );
            }

            // Move to the last ID from this batch
            // before reading the next batch.
            lastId = customers[^1].Id;
        }
    }

    // Processes one customer:
    //
    // Semaphore → API → Database update → Result
    private async Task<SyncResult> ProcessCustomerAsync(
        Customer customer,
        CancellationToken cancellationToken)
    {
        // Wait for an available concurrency slot.
        await _semaphore.WaitAsync(
            cancellationToken
        );

        try
        {
            // Synchronize the customer with the external API.
            SyncResult result =
                await _apiService.SyncCustomerAsync(
                    customer,
                    cancellationToken
                );

            // Mark the customer as synchronized
            // only when the API operation succeeds.
            if (result.Success)
            {
                await _repository.MarkAsSyncedAsync(
                    customer.Id,
                    cancellationToken
                );
            }

            return result;
        }
        finally
        {
            // Always release the semaphore slot,
            // even if an exception occurs.
            _semaphore.Release();
        }
    }
}