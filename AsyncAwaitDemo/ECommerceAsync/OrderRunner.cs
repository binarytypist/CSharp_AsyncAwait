public static class OrderRunner
{
    // Main method for running the order dashboard demo.
    //
    // Program.cs only needs to call:
    //
    // await OrderRunner.RunAsync();
    public static async Task RunAsync()
    {
        // Create one HttpClient instance.
        //
        // The same HttpClient is shared by all
        // three services.
        //
        // This allows the services to make HTTP
        // requests without creating separate
        // HttpClient instances.
        using HttpClient httpClient = new();


        // Create the CustomerService.
        //
        // Pass the shared HttpClient to the service.
        CustomerService customer =
            new(httpClient);


        // Create the OrderService.
        //
        // It also uses the same HttpClient.
        OrderService order =
            new(httpClient);


        // Create the ProductService.
        //
        // Again, the same HttpClient is reused.
        ProductService product =
            new(httpClient);


        // Create the OrderAggregator.
        //
        // The aggregator receives the three services
        // it needs to build the dashboard.
        //
        // Dependency flow:
        //
        // OrderAggregator
        //      │
        //      ├── CustomerService
        //      ├── OrderService
        //      └── ProductService
        OrderAggregator aggregator =
            new(
                customer,
                order,
                product
            );


        // Create a CancellationTokenSource with
        // a 10-second timeout.
        //
        // If the operation takes longer than
        // 10 seconds, cancellation is requested.
        //
        // The token will be passed down to the
        // HTTP requests.
        using CancellationTokenSource cts =
            new(TimeSpan.FromSeconds(10));


        try
        {
            // Start the dashboard operation.
            //
            // The cancellation token travels through:
            //
            // OrderRunner
            //      ↓
            // OrderAggregator
            //      ↓
            // CustomerService
            // OrderService
            // ProductService
            //
            // The aggregator uses Task.WhenAll()
            // to wait for all three operations.
            OrderDashboard result =
                await aggregator.GetDashboardAsync(
                    cts.Token
                );


            // Display the customer result.
            Console.WriteLine();
            Console.WriteLine("Customer:");
            Console.WriteLine(result.Customer);

            // Display the order result.
            Console.WriteLine();
            Console.WriteLine("Order:");
            Console.WriteLine(result.Order);

            // Display the product result.
            Console.WriteLine();
            Console.WriteLine("Product:");
            Console.WriteLine(result.Product);
        }
        catch (OperationCanceledException)
        {
            // This runs if cancellation occurs.
            //
            // For example:
            //
            // 10-second timeout reached
            // OR
            // another part of the application
            // requested cancellation.
            Console.WriteLine(
                "Request cancelled."
            );
        }
    }
}