namespace CustomerSyncProcessor.Models;

// Represents the result of synchronizing
// one customer with the external service.
public record SyncResult(
    int CustomerId,
    bool Success,
    string Message
);