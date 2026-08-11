public record OrderDashboard(
    // Customer information returned by CustomerService.
    string Customer,

    // Order information returned by OrderService.
    string Order,

    // Product information returned by ProductService.
    string Product
);