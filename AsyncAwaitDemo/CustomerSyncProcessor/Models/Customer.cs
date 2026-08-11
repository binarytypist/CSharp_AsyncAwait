namespace CustomerSyncProcessor.Models;

// Represents one customer from PostgreSQL.
public record Customer(
    int Id,
    string Name,
    string Email,
    bool IsSynced,
    DateTime? LastSyncedAt
);