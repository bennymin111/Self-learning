# Microservices Boundaries

This document explains how the current monolith is structured with clear service boundaries, and how it could be split into independent microservices.

---

## Current State: Monolith with Service Boundaries

The project is a **modular monolith** — a single deployable unit where each domain area is isolated behind an interface. This gives the benefits of microservices (clear boundaries, testability, swappability) without the operational complexity (network latency, distributed transactions, deployment coordination).

```
┌─────────────────────────────────────────────────────────────┐
│                        Oms.Api                               │
│                   (Single Process)                            │
│                                                              │
│  ┌──────────────┐  ┌──────────────┐  ┌──────────────────┐   │
│  │ OrderService  │  │CustomerService│  │ ProductService   │   │
│  │              │  │              │  │ InventoryService  │   │
│  └──────┬───────┘  └──────┬───────┘  └────────┬─────────┘   │
│         │                 │                    │              │
│         └────────┬────────┴────────────────────┘              │
│                  │                                            │
│          ┌───────▼────────┐                                   │
│          │  IMessageBus   │  ← service boundary abstraction   │
│          └───────┬────────┘                                   │
│                  │                                            │
│    ┌─────────────┼─────────────┐                              │
│    ▼             ▼             ▼                              │
│ MongoDB       Redis       RabbitMQ                           │
└─────────────────────────────────────────────────────────────┘
```

---

## Proposed Microservice Split

### 1. Order Service

**Responsibility:** Order lifecycle management (create, status transitions, cancellation)

| Aspect | Detail |
|--------|--------|
| Data store | MongoDB — `orders` collection |
| Publishes | `order.created`, `order.status-changed` |
| Consumes | `inventory.reserved` (to confirm order), `payment.received` |
| API | `POST /api/orders`, `GET /api/orders/{id}`, `PATCH /api/orders/{id}/status` |

**Current code:** `OrderService.cs`, `OrderRepository.cs`, `Order.cs`, `OrderItem.cs`

### 2. Customer Service

**Responsibility:** Customer registration, profile management, order history queries

| Aspect | Detail |
|--------|--------|
| Data store | MongoDB — `customers` collection |
| Publishes | `customer.created`, `customer.updated` |
| Consumes | `order.created` (to update customer's order list) |
| API | `POST /api/customers`, `GET /api/customers/{id}` |

**Current code:** `CustomerService.cs`, `CustomerRepository.cs`, `Customer.cs`

### 3. Inventory Service

**Responsibility:** Product catalogue, stock levels, reservation

| Aspect | Detail |
|--------|--------|
| Data store | MongoDB — `products` collection |
| Publishes | `inventory.reserved`, `inventory.low-stock` |
| Consumes | `order.created` (to reserve stock), `order.cancelled` (to release stock) |
| API | `GET /api/products`, `POST /api/products`, `GET /api/products/search` |

**Current code:** `ProductService.cs`, `InventoryService.cs`, `ProductRepository.cs`, `Product.cs`

### 4. Notification Service

**Responsibility:** Sends notifications (email, push, in-app) in response to domain events

| Aspect | Detail |
|--------|--------|
| Data store | None (stateless) or Redis for deduplication |
| Publishes | None |
| Consumes | `order.created`, `order.status-changed`, `inventory.low-stock` |
| API | None (event-driven only) |

**Current code:** Would be new — currently events are published but not consumed by a notification handler.

---

## IMessageBus as the Service Boundary

The `IMessageBus` interface is the key abstraction that enables the split:

```csharp
public interface IMessageBus
{
    Task PublishAsync<T>(string topic, T message, CancellationToken ct = default);
    Task SubscribeAsync<T>(string topic, Func<T, Task> handler, CancellationToken ct = default);
}
```

**In the monolith:** `InMemoryMessageBus` — messages are delivered in-process via serialized byte arrays. Zero network overhead, but messages do not survive process restarts.

**In microservices:** `RabbitMqMessageBus` — messages are published to durable RabbitMQ queues. Each microservice subscribes to the topics it cares about.

The swap is a single line in `DependencyInjection.cs`:

```csharp
// Monolith (development)
services.AddSingleton<IMessageBus, InMemoryMessageBus>();

// Microservices (production)
services.AddSingleton<IMessageBus, RabbitMqMessageBus>();
```

No service code changes. No repository changes. No domain changes.

---

## Event-Driven Communication Patterns

### Choreography (Current Approach)

Each service publishes events without knowing who consumes them. Services react independently:

```
OrderService                          InventoryService
    │                                       │
    ├── publish("order.created") ──────────►│
    │                                       ├── reserve stock
    │◄── publish("inventory.reserved") ─────┤
    ├── confirm order                       │
    │                                       │
```

**Pros:** Services are fully decoupled. Adding a new consumer (e.g., Notification Service) requires no changes to the publisher.

**Cons:** Hard to trace the full workflow. No central place that defines the business process.

### Orchestration (Alternative)

A dedicated orchestrator (saga) coordinates the workflow:

```
OrderSaga
    │
    ├── command: ReserveInventory ──► InventoryService
    │◄── reply: InventoryReserved ───┤
    │
    ├── command: ChargePayment ─────► PaymentService
    │◄── reply: PaymentCharged ──────┤
    │
    ├── command: ConfirmOrder ──────► OrderService
    │
```

**Pros:** Business process is visible in one place. Easier to handle compensation (rollback).

**Cons:** The orchestrator becomes a coupling point. More complex to implement.

### This Project's Choice

The project uses **choreography** — services publish domain events (`OrderCreatedEvent`, `OrderStatusChangedEvent`) and interested services subscribe. This matches the current scale and keeps the architecture simple. The `IMessageBus` abstraction means switching to orchestration later would only require adding a saga service, not rewriting existing services.

---

## When to Split

The monolith should remain a monolith until one of these conditions is met:

1. **Independent scaling** — the Order Service needs 10x the compute of the Customer Service
2. **Independent deployment** — teams need to deploy order changes without risking customer features
3. **Technology divergence** — one service needs a different runtime (e.g., Python ML for recommendations)
4. **Fault isolation** — a crash in notification processing should not take down order creation

Until then, the modular monolith provides the same logical boundaries with simpler operations.
