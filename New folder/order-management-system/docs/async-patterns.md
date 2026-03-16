# Async/Await Patterns in C#

This document explains the asynchronous programming patterns used throughout the Order Management System backend.

---

## I/O-Bound vs CPU-Bound Operations

The fundamental distinction in async programming is whether work is **I/O-bound** (waiting for external systems) or **CPU-bound** (computing on the processor).

### I/O-Bound (async/await — no new threads)

Most operations in this project are I/O-bound:

| Operation | File | What It Awaits |
|-----------|------|---------------|
| MongoDB queries | `OrderRepository.cs` | Network round-trip to MongoDB |
| Redis cache reads | `RedisCacheService.cs` | Network round-trip to Redis |
| RabbitMQ publish | `RabbitMqMessageBus.cs` | Network send to RabbitMQ broker |
| HTTP requests | API controllers | Client request/response cycle |

When `await _collection.FindAsync(filter)` executes:
1. The MongoDB driver sends the query over the network
2. The calling thread is **released back to the thread pool** (not blocked)
3. When the response arrives, a thread pool thread picks up the continuation
4. No new thread was created — the I/O completion port handles the notification

This is why `async/await` scales: 100 concurrent database queries do not require 100 threads.

### CPU-Bound (Task.Run)

CPU-bound work should use `Task.Run` to execute on a thread pool thread, avoiding blocking the calling context. The `InMemoryGraphService.GetRecommendations` BFS traversal is an example of CPU-bound work — if the graph were large, wrapping it in `Task.Run` would prevent blocking the request thread.

---

## CancellationToken Propagation

Every async method in the project accepts and propagates `CancellationToken`:

```csharp
// Service layer — receives token from controller
public async Task<Order?> GetOrderByIdAsync(string id, CancellationToken cancellationToken = default)
{
    return await orderRepository.GetByIdAsync(id, cancellationToken);
}

// Repository layer — passes token to MongoDB driver
public async Task<Order?> GetByIdAsync(string id, CancellationToken cancellationToken = default)
{
    var filter = Builders<Order>.Filter.Eq(o => o.Id, id);
    using var cursor = await _collection.FindAsync(filter, cancellationToken: cancellationToken);
    return await cursor.FirstOrDefaultAsync(cancellationToken);
}
```

**Why this matters:**
- When a client disconnects mid-request, ASP.NET Core signals the `CancellationToken`
- The MongoDB driver checks the token and aborts the query rather than completing wasted work
- Without propagation, cancelled requests would still consume database connections and thread pool time

The pattern is consistent across all layers:
- **Controller** → receives `CancellationToken` from the framework
- **Service** → passes it to the repository and message bus
- **Repository** → passes it to the MongoDB/Redis driver
- **MessageBus** → passes it to RabbitMQ client operations

---

## Task.WhenAll for Concurrent Operations

When multiple independent I/O operations are needed, `Task.WhenAll` runs them concurrently rather than sequentially:

```csharp
// Sequential — takes ~300ms (100ms + 100ms + 100ms)
var orders = await orderRepository.GetAllAsync(ct);
var customers = await customerRepository.GetAllAsync(ct);
var products = await productRepository.GetAllAsync(ct);

// Concurrent — takes ~100ms (all three run simultaneously)
var ordersTask = orderRepository.GetAllAsync(ct);
var customersTask = customerRepository.GetAllAsync(ct);
var productsTask = productRepository.GetAllAsync(ct);
await Task.WhenAll(ordersTask, customersTask, productsTask);
```

This pattern is especially valuable for dashboard endpoints that aggregate data from multiple collections.

---

## ConfigureAwait(false) in Library Code

In library/infrastructure code that does not need to return to the original synchronization context:

```csharp
// In RedisCacheService (infrastructure layer — no UI context)
var value = await db.StringGetAsync(key).ConfigureAwait(false);
```

**When to use it:**
- Infrastructure and library code that never touches UI or HttpContext
- Avoids unnecessary context switching back to the request synchronization context
- Slightly improves throughput under high load

**When NOT to use it:**
- In ASP.NET Core controllers (ASP.NET Core has no synchronization context, so it is a no-op, but the convention remains for library portability)
- In code that accesses `HttpContext` or other context-dependent state after the await

---

## Background Services with ExecuteAsync

Long-running background tasks in .NET use `BackgroundService.ExecuteAsync`:

```csharp
public class OrderEventProcessor : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        await messageBus.SubscribeAsync<OrderCreatedMessage>(
            "order.created",
            async msg => { /* process event */ },
            stoppingToken);

        // Keep running until the application shuts down
        await Task.Delay(Timeout.Infinite, stoppingToken);
    }
}
```

**Key points:**
- `ExecuteAsync` receives a `CancellationToken` that fires on application shutdown (`SIGTERM`, `Ctrl+C`)
- The method runs for the lifetime of the application
- Subscriptions to RabbitMQ/InMemory bus are established once and maintained
- The `stoppingToken` ensures clean shutdown — in-flight messages finish, then the service stops

---

## Async Middleware Pipeline

ASP.NET Core's middleware pipeline is inherently async:

```csharp
app.UseHttpsRedirection();   // async middleware
app.UseAuthorization();       // async middleware
app.MapControllers();         // async endpoint routing
```

Each middleware calls `await next(context)` to invoke the next middleware in the pipeline. This means:
- Request processing is non-blocking throughout the pipeline
- Middleware can perform async I/O (logging, authentication token validation, rate limiting) without blocking threads
- The thread pool can handle thousands of concurrent requests because no thread is blocked waiting

### Request Flow

```
Client Request
    ↓
[HttpsRedirection Middleware] — async
    ↓ await next(context)
[Authorization Middleware] — async
    ↓ await next(context)
[Routing Middleware] — async
    ↓ await next(context)
[Controller Action] — async
    ↓ await service.Method(ct)
[Service Layer] — async
    ↓ await repository.Method(ct)
[MongoDB Driver] — I/O wait (thread released)
    ↓ response arrives
[Back up the pipeline] — each middleware resumes
    ↓
Client Response
```

No thread is blocked at any point in this flow. The thread pool thread is released during the MongoDB I/O wait and reclaimed when the response arrives.
