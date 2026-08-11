namespace OrderProcessingSystem.Models;

public record OrderResult(
    int OrderId,
    bool Success,
    string Message
);