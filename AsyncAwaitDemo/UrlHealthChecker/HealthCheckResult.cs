// A record is used to represent the result of one health check.
//
// It contains only data; it does not contain business logic.
public record HealthCheckResult(

    // The URL that was checked.
    string Url,

    // true  = request succeeded
    // false = request failed
    bool IsHealthy,

    // HTTP status code returned by the server.
    //
    // int? means the value can also be null.
    //
    // It will be null if we could not receive
    // an HTTP response at all.
    int? StatusCode,

    // How long the HTTP request took in milliseconds.
    long ResponseTimeMs,

    // Error message if something went wrong.
    //
    // string? means this can be null.
    string? Error
);