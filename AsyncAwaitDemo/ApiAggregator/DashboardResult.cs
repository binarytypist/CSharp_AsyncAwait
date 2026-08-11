
// record is mainly used in C# when you want to represent data, rather than an object whose main purpose is to perform behavior.
public record DashboardResult(
    string Weather,
    string ExchangeRate,
    string News
);