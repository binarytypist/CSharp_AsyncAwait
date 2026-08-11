# CSharp_AsyncAwait

A collection of practical C# examples demonstrating `async`/`await` patterns and common concurrency techniques in .NET 10.

## Overview

This project is a console application (`Program.cs`) that runs through a series of self-contained demos, each showcasing a different asynchronous programming concept commonly used in real-world .NET backend applications.

## Demos

| # | Demo | Location | Concepts Demonstrated |
|---|------|----------|------------------------|
| 1 | Task.WhenAll | `AsyncAwaitDemo/Basic/TaskWhenAllDemo.cs` | Running multiple independent async operations concurrently and awaiting them all |
| 2 | CancellationToken | `AsyncAwaitDemo/Basic/CancellationTokenDemo.cs` | Cancelling an in-progress asynchronous operation |
| 3 | SemaphoreSlim | `AsyncAwaitDemo/Basic/SemaphoreSlimDemo.cs` | Limiting the degree of concurrency for a set of jobs |
| 4 | Async File Processor | `AsyncAwaitDemo/AsyncFileProcessor/` | A realistic download → process → save workflow combining `async`/`await`, `Task.WhenAll`, `CancellationToken`, `SemaphoreSlim` and service classes |
| 5 | Order Dashboard / API Aggregator | `AsyncAwaitDemo/ECommerceAsync/`, `AsyncAwaitDemo/ApiAggregator/` | Aggregating results from multiple independent "HTTP-like" services concurrently |
| 6 | URL Health Checker | `AsyncAwaitDemo/UrlHealthChecker/` | Checking multiple URLs concurrently using `HttpClient`, timeouts, cancellation, records, and dependency injection |
| 7 | Customer Sync Processor | `AsyncAwaitDemo/CustomerSyncProcessor/` | Syncing customer data from an external API into a repository/data store asynchronously |

## Project Structure

```
CSharp_AsyncAwait/
├── Program.cs                         # Entry point; runs each demo in sequence
├── AsyncAwaitDemo/
│   ├── Basic/                         # Fundamental async patterns
│   ├── AsyncFileProcessor/            # File download/process/save pipeline
│   ├── ApiAggregator/                 # Concurrent service aggregation
│   ├── ECommerceAsync/                # Order/customer/product dashboard
│   ├── UrlHealthChecker/              # Concurrent URL health checks
│   └── CustomerSyncProcessor/         # Customer data synchronization
└── CSharp_AsyncAwait.csproj
```

## Requirements

- .NET 10 SDK
- Visual Studio 2022/2026 (or any editor with C# support)

## Getting Started

1. Clone or open the solution: `CSharp_AsyncAwait.slnx`
2. Restore and build the project.
3. Run the application:

   ```powershell
   dotnet run --project CSharp_AsyncAwait.csproj
   ```

Each demo will execute in sequence and print its output to the console, illustrating the async workflow described above.

## Purpose

This repository is intended as a learning resource for understanding and practicing `async`/`await` in C#, including:

- Task composition (`Task.WhenAll`)
- Cooperative cancellation (`CancellationToken`)
- Throttling concurrency (`SemaphoreSlim`)
- Building realistic async service/repository layers
- Aggregating results from multiple concurrent operations
