namespace OrderProcessingSystem.Models;

public record PaymentResult(
    bool Success,
    string Message
);