public class OrderAggregator
{
    // References to the three services that provide
    // the information needed for our order dashboard.
    //
    // CustomerService → customer information
    // OrderService    → order information
    // ProductService  → product information
    private readonly CustomerService _customer;
    private readonly OrderService _order;
    private readonly ProductService _product;


    // Receive the required services through the constructor.
    //
    // This is dependency injection.
    //
    // OrderAggregator does not create these services.
    // They are provided from outside.
    public OrderAggregator(
        CustomerService customer,
        OrderService order,
        ProductService product)
    {
        _customer = customer;
        _order = order;
        _product = product;
    }


    // Retrieves all information needed for the
    // order dashboard.
    //
    // Task<OrderDashboard> means:
    //
    // "This method will asynchronously produce
    // an OrderDashboard."
    public async Task<OrderDashboard> GetDashboardAsync(
        CancellationToken cancellationToken)
    {
        // Start the customer request.
        //
        // We DON'T await here.
        //
        // The method starts the asynchronous operation
        // and immediately gives us a Task<string>.
        Task<string> customerTask =
            _customer.GetCustomerAsync(
                cancellationToken
            );


        // Start the order request.
        //
        // Again, we don't await immediately.
        //
        // Customer and Order requests can now run
        // concurrently.
        Task<string> orderTask =
            _order.GetOrderAsync(
                cancellationToken
            );


        // Start the product request.
        //
        // Now all three operations have been started.
        Task<string> productTask =
            _product.GetProductAsync(
                cancellationToken
            );


        // Wait asynchronously until ALL three
        // operations have completed.
        //
        // Conceptually:
        //
        // Customer=> Task.WhenAll() 
        //                 
        // Order=> Task.WhenAll()
        //                
        // Product=> Task.WhenAll()
        //
        // Task.WhenAll() creates a Task that represents
        // completion of all three existing tasks.
        await Task.WhenAll(
            customerTask,
            orderTask,
            productTask
        );


        // At this point all three tasks have completed.
        //
        // Awaiting each task now retrieves its result.
        //
        // customerTask → string
        // orderTask    → string
        // productTask  → string
        //
        // We combine the three results into one
        // OrderDashboard object.
        return new OrderDashboard(
            await customerTask,
            await orderTask,
            await productTask
        );
    }
}