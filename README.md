# CSharp_AsyncAwait

A practical C#/.NET 10 learning project demonstrating `async`/`await`, task composition, cancellation, concurrency control, HTTP communication, database operations, and real-world asynchronous processing patterns.

The project starts with fundamental async concepts and gradually moves toward realistic backend scenarios involving databases, external APIs, concurrency limits, and order processing.

---

## Overview

This is a console application containing a collection of self-contained asynchronous programming examples.

The examples are designed to demonstrate how asynchronous programming is used in real-world .NET backend applications.

The project progresses from:

```text
Basic async/await
        ↓
Task composition
        ↓
Cancellation
        ↓
Concurrency control
        ↓
HTTP communication
        ↓
Database communication
        ↓
Batch processing
        ↓
External API synchronization
        ↓
Order processing
```

---

# Demos

| # | Demo                    | Location                                        | Concepts Demonstrated                                                                                      |
| - | ----------------------- | ----------------------------------------------- | ---------------------------------------------------------------------------------------------------------- |
| 1 | Task.WhenAll            | `AsyncAwaitDemo/Basic/TaskWhenAllDemo.cs`       | Running multiple independent asynchronous operations concurrently                                          |
| 2 | CancellationToken       | `AsyncAwaitDemo/Basic/CancellationTokenDemo.cs` | Cooperative cancellation of asynchronous operations                                                        |
| 3 | SemaphoreSlim           | `AsyncAwaitDemo/Basic/SemaphoreSlimDemo.cs`     | Limiting the number of concurrent operations                                                               |
| 4 | Async File Processor    | `AsyncAwaitDemo/AsyncFileProcessor/`            | Download → process → save workflow using async/await, `Task.WhenAll`, cancellation and concurrency control |
| 5 | API Aggregator          | `AsyncAwaitDemo/ApiAggregator/`                 | Calling multiple independent HTTP services concurrently and combining their results                        |
| 6 | E-Commerce Dashboard    | `AsyncAwaitDemo/ECommerceAsync/`                | Combining customer, order and product services using asynchronous service orchestration                    |
| 7 | URL Health Checker      | `AsyncAwaitDemo/UrlHealthChecker/`              | Concurrent HTTP requests, timeouts, cancellation, records and dependency injection                         |
| 8 | Customer Sync Processor | `AsyncAwaitDemo/CustomerSyncProcessor/`         | Reading database records in batches and synchronizing them with an external API                            |
| 9 | Order Processing System | `OrderProcessingSystem/`                        | Database-driven order processing, external services, asynchronous workflows and business orchestration     |

---

# 1. Task.WhenAll

**Location:**

```text
AsyncAwaitDemo/Basic/TaskWhenAllDemo.cs
```

Demonstrates how multiple independent asynchronous operations can be started together and awaited as a group.

Example:

```text
Database Backup ─────┐
Send Emails ─────────┼──→ Task.WhenAll()
Generate Report ─────┘
```

Useful when operations are independent and do not need to wait for one another.

---

# 2. CancellationToken

**Location:**

```text
AsyncAwaitDemo/Basic/CancellationTokenDemo.cs
```

Demonstrates cooperative cancellation.

```text
Start operation
      ↓
Cancellation requested
      ↓
Operation stops
```

`CancellationToken` is commonly used with:

* HTTP requests
* Database queries
* File processing
* Background workers
* Long-running operations

---

# 3. SemaphoreSlim

**Location:**

```text
AsyncAwaitDemo/Basic/SemaphoreSlimDemo.cs
```

Demonstrates asynchronous concurrency throttling.

For example:

```text
10 jobs
   ↓
SemaphoreSlim(3)
   ↓
3 jobs at a time
```

This prevents applications from overwhelming:

* APIs
* Databases
* External services
* File systems
* Network resources

---

# 4. Async File Processor

**Location:**

```text
AsyncAwaitDemo/AsyncFileProcessor/
```

Demonstrates a more realistic asynchronous workflow:

```text
Download file
      ↓
Process file
      ↓
Save file
```

This example combines:

* `async` / `await`
* `Task.WhenAll`
* `CancellationToken`
* `SemaphoreSlim`
* Service classes
* Result objects
* Dependency injection concepts

---

# 5. API Aggregator

**Location:**

```text
AsyncAwaitDemo/ApiAggregator/
```

Demonstrates how a backend service can call several independent APIs concurrently.

Example:

```text
Weather API ────────┐
Exchange API ───────┼──→ Task.WhenAll()
News API ───────────┘
                         ↓
                  DashboardResult
```

Instead of doing:

```text
Weather
  ↓
wait
  ↓
Exchange
  ↓
wait
  ↓
News
```

the operations can execute concurrently:

```text
Weather ────────────────┐
Exchange ───────────────┼──→ Result
News ───────────────────┘
```

---

# 6. E-Commerce Dashboard

**Location:**

```text
AsyncAwaitDemo/ECommerceAsync/
```

Demonstrates a realistic e-commerce-style aggregation workflow.

The application retrieves:

```text
Customer
Order
Product
```

and combines the results into an `OrderDashboard`.

This demonstrates how a backend API might build a response from several independent services.

---

# 7. URL Health Checker

**Location:**

```text
AsyncAwaitDemo/UrlHealthChecker/
```

Demonstrates asynchronous network monitoring.

Example:

```text
example.com ────────┐
google.com ─────────┤
github.com ─────────┼──→ Health Results
microsoft.com ──────┘
```

Concepts include:

* `HttpClient`
* Concurrent HTTP requests
* `Task.WhenAll`
* Cancellation
* Request timeouts
* `CancellationToken`
* Records
* Dependency injection

This is similar to functionality used in monitoring and infrastructure tools.

---

# 8. Customer Sync Processor

**Location:**

```text
AsyncAwaitDemo/CustomerSyncProcessor/
```

This is one of the more realistic examples in the project.

The application reads customers from PostgreSQL and synchronizes them with an external API.

Architecture:

```text
PostgreSQL
    │
    ▼
CustomerRepository
    │
    ▼
CustomerSyncService
    │
    ├───────────────┐
    ▼               ▼
Customer API     SemaphoreSlim
    │               │
    └───────┬───────┘
            ▼
      Mark as Synced
            │
            ▼
        PostgreSQL
```

Concepts demonstrated:

* PostgreSQL
* Npgsql
* Async database operations
* `CancellationToken`
* `Task.WhenAll`
* `SemaphoreSlim`
* Batch processing
* Keyset pagination
* HTTP communication
* Repository pattern
* Service layer
* Manual dependency injection
* Result records

The synchronization uses a batch-based approach rather than loading the entire database into memory.

---

# 9. Order Processing System

**Location:**

```text
OrderProcessingSystem/
```

This is the latest and most advanced example in the project.

It simulates a backend order-processing system.

The workflow is:

```text
PostgreSQL
    │
    ▼
Read Pending Orders
    │
    ▼
OrderProcessor
    │
    ├───────────────┐
    ▼               ▼
Payment Service   Inventory Service
    │               │
    └───────┬───────┘
            ▼
       Complete Order
            │
            ▼
        PostgreSQL
```

The project demonstrates how asynchronous operations can be combined to build a realistic backend workflow.

Current concepts include:

* PostgreSQL
* Npgsql
* `HttpClient`
* `async` / `await`
* `CancellationToken`
* Service classes
* Repository pattern
* Dependency injection concepts
* Database updates
* External API calls
* Business logic orchestration

---

# Project Structure

```text
CSharp_AsyncAwait/
│
├── Program.cs
│
├── AsyncAwaitDemo/
│   │
│   ├── Basic/
│   │   ├── TaskWhenAllDemo.cs
│   │   ├── CancellationTokenDemo.cs
│   │   └── SemaphoreSlimDemo.cs
│   │
│   ├── AsyncFileProcessor/
│   │   ├── Models/
│   │   ├── Services/
│   │   └── Runner/
│   │
│   ├── ApiAggregator/
│   │   ├── Services/
│   │   ├── Models/
│   │   └── Runner/
│   │
│   ├── ECommerceAsync/
│   │   ├── Services/
│   │   ├── Models/
│   │   └── Runner/
│   │
│   ├── UrlHealthChecker/
│   │   ├── Services/
│   │   ├── Models/
│   │   └── Runner/
│   │
│   └── CustomerSyncProcessor/
│       ├── Configuration/
│       ├── Data/
│       ├── Models/
│       ├── Services/
│       └── Runner/
│
├── OrderProcessingSystem/
│   │
│   ├── Configuration/
│   │   └── DatabaseConfig.cs
│   │
│   ├── Models/
│   │   ├── Order.cs
│   │   ├── OrderResult.cs
│   │   └── PaymentResult.cs
│   │
│   ├── Data/
│   │   └── OrderRepository.cs
│   │
│   ├── Services/
│   │   ├── OrderReaderService.cs
│   │   ├── OrderProcessor.cs
│   │   ├── PaymentService.cs
│   │   └── InventoryService.cs
│   │
│   ├── Workers/
│   │   └── OrderWorker.cs
│   │
│   └── Runner/
│       └── OrderProcessingRunner.cs
│
└── CSharp_AsyncAwait.csproj
```

---

# Technologies

The project currently uses:

* C#
* .NET 10
* `async` / `await`
* `Task`
* `Task.WhenAll`
* `CancellationToken`
* `CancellationTokenSource`
* `SemaphoreSlim`
* `HttpClient`
* PostgreSQL
* Npgsql
* Records
* Repository pattern
* Service layer
* Dependency injection concepts

---

# Database

The database-based projects use PostgreSQL.

For the Order Processing System:

```text
Database: OrderProcessingDB
Host: localhost
Port: 5434
```

Example table:

```sql
CREATE TABLE Orders
(
    id SERIAL PRIMARY KEY,
    customer_id INTEGER NOT NULL,
    amount DECIMAL(10,2) NOT NULL,
    status VARCHAR(50) NOT NULL
);
```

Example data:

```sql
INSERT INTO Orders
    (customer_id, amount, status)
VALUES
    (1, 49.99, 'Pending'),
    (2, 129.50, 'Pending'),
    (3, 79.99, 'Pending'),
    (4, 249.00, 'Pending'),
    (5, 19.99, 'Pending');
```

---

# Requirements

* .NET 10 SDK
* PostgreSQL
* Npgsql
* Visual Studio 2022/2026, VS Code, or another C# editor

---

# Getting Started

Clone or open the repository:

```powershell
git clone <repository-url>
cd CSharp_AsyncAwait
```

Restore dependencies:

```powershell
dotnet restore
```

Build:

```powershell
dotnet build
```

Run:

```powershell
dotnet run
```

---

# Learning Progression

The project is intentionally organized from simpler concepts to more realistic backend scenarios.

### Beginner

```text
async
await
Task
Task.Delay
```

### Intermediate

```text
Task.WhenAll
CancellationToken
CancellationTokenSource
SemaphoreSlim
HttpClient
```

### Advanced

```text
Batch processing
Database async operations
Concurrency throttling
Service orchestration
Repository pattern
External API synchronization
Keyset pagination
```

### Next Level

The project can later be extended with:

```text
IAsyncEnumerable<T>
        ↓
System.Threading.Channels
        ↓
Producer / Consumer
        ↓
Multiple Workers
        ↓
Retry Policies
        ↓
Timeouts
        ↓
BackgroundService
        ↓
Dependency Injection
        ↓
Logging
        ↓
Configuration
        ↓
Resilience
```

---

# Purpose

The goal of this repository is not simply to learn the syntax of `async` and `await`.

The goal is to understand how asynchronous programming is used to build real-world .NET applications that communicate with:

```text
          ┌───────────────┐
          │   PostgreSQL  │
          └───────┬───────┘
                  │
                  ▼
          ┌───────────────┐
          │ .NET Backend  │
          └───────┬───────┘
                  │
          ┌───────┴────────┐
          ▼                ▼
   External APIs       Other Services
          │                │
          └───────┬────────┘
                  ▼
          Async Processing
                  │
                  ▼
          Concurrent Workers
```

The project therefore focuses on practical concepts that are frequently encountered when developing modern C#/.NET backend systems.

---

## Main Concepts Learned

By completing this project, you will practice:

* How `async` and `await` work
* How `Task` represents asynchronous work
* How to execute independent operations concurrently
* How `Task.WhenAll` works
* How cooperative cancellation works
* How to limit concurrency with `SemaphoreSlim`
* How to perform asynchronous HTTP requests
* How to perform asynchronous PostgreSQL operations
* How to process database records in batches
* How to synchronize database data with an external API
* How to structure services and repositories
* How to orchestrate multiple asynchronous operations
* How to build realistic asynchronous backend workflows
