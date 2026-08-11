namespace OrderProcessingSystem.Models;

public record Order(
    int Id,
    int CustomerId,
    decimal Amount,
    string Status
);