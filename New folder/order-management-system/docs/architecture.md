# Clean / Onion Architecture

## Overview

This project follows Clean Architecture (also called Onion Architecture), where dependencies point **inward** — outer layers depend on inner layers, never the reverse. The domain sits at the centre and has zero external dependencies.

## Dependency Direction

```
                    ┌──────────────────────────────────────┐
                    │            Oms.Api                    │
                    │    (Composition Root / Entry Point)   │
                    │  Controllers, Program.cs, Middleware  │
                    └───────────────┬──────────────────────┘
                                    │ references
                    ┌───────────────▼──────────────────────┐
                    │        Oms.Infrastructure             │
                    │  MongoDB Repos, Redis Cache,          │
                    │  RabbitMQ / InMemory MessageBus,      │
                    │  InMemoryGraphService                 │
                    └───────────────┬──────────────────────┘
                                    │ references
                    ┌───────────────▼──────────────────────┐
                    │        Oms.Application                │
                    │  Services, DTOs, Mappers,             │
                    │  Interface definitions                │
                    └───────────────┬──────────────────────┘
                                    │ references
                    ┌───────────────▼──────────────────────┐
                    │           Oms.Domain                  │
                    │  Entities, Value Objects, Enums,      │
                    │  Domain Events, Abstractions          │
                    │  (ZERO external dependencies)         │
                    └──────────────────────────────────────┘

        Dependency direction: Api → Infrastructure → Application → Domain
```

## Layer Responsibilities

### Domain (`Oms.Domain`)

The innermost layer. Contains the core business logic and has **no references** to any other project or external NuGet package.

| Folder | Purpose | Examples |
|--------|---------|---------|
| `Entities/` | Aggregate roots and entities | `Order`, `Customer`, `Product`, `OrderItem`, `Address` |
| `ValueObjects/` | Immutable types with value equality | `Money` (operator +, currency check), `EmailAddress` (regex validation), `Address` |
| `Enums/` | Domain enumerations | `OrderStatus`, `OrderStatusFlags` ([Flags]), `Permission` ([Flags]) |
| `Events/` | Domain events | `OrderCreatedEvent`, `OrderStatusChangedEvent` |
| `Interfaces/` | Port definitions (abstractions) | `IOrderRepository`, `IMessageBus`, `ICacheService`, `IGraphService` |

Key design decisions:
- `Money` is a `sealed record` with operator overloading — enforces same-currency arithmetic at the domain level.
- `EmailAddress` uses `GeneratedRegex` (source-generated regex) for compile-time performance.
- `OrderStatusFlags` uses `[Flags]` to combine fulfilment steps (`ReadyForShipment = PaymentReceived | InventoryReserved | Packed`).
- `Permission` uses `[Flags]` for role-based access bitmasks (`Admin = Read | Write | Delete | ManageUsers | ManageOrders | ViewReports`).

### Application (`Oms.Application`)

Orchestrates use cases. Depends only on Domain. Defines service interfaces and DTOs.

| Folder | Purpose |
|--------|---------|
| `Services/` | Use-case orchestration (`OrderService`, `CustomerService`, `ProductService`, `InventoryService`) |
| `DTOs/` | Data transfer objects for API boundaries (`CreateOrderRequest`, `OrderDto`, etc.) |
| `Mapping/` | Manual mappers between entities and DTOs |
| `Contracts/` | Message contracts for the message bus (`OrderCreatedMessage`, `OrderStatusChangedMessage`) |
| `Interfaces/` | Service interfaces (`IOrderService`, `ICustomerService`, `IProductService`) |

The `OrderService` demonstrates the pattern clearly: it receives `IOrderRepository` and `IMessageBus` via constructor injection, orchestrates the creation flow (validate → persist → publish event), and never touches infrastructure details.

### Infrastructure (`Oms.Infrastructure`)

Implements the interfaces defined in Domain and Application. This is where all external dependencies live.

| Folder | Purpose | Technology |
|--------|---------|------------|
| `Persistence/` | Repository implementations | MongoDB driver |
| `Caching/` | Cache implementation | StackExchange.Redis |
| `Messaging/` | Message bus implementations | InMemory (dev) / RabbitMQ (prod) |
| `Graph/` | Graph service implementation | In-memory adjacency list with BFS |

The `DependencyInjection` static class registers all infrastructure services into the DI container, making it easy to swap implementations.

### Api (`Oms.Api`)

The composition root. Configures the DI container, middleware pipeline, and HTTP endpoints. References all other layers to wire them together in `Program.cs`.

## Why This Structure Matters

1. **Testability** — Domain and Application layers can be tested without databases, message brokers, or HTTP servers.
2. **Swappability** — Changing from MongoDB to PostgreSQL only affects `Oms.Infrastructure`. Changing from RabbitMQ to an in-memory bus is a single DI registration change.
3. **Domain isolation** — Business rules in `Order.Confirm()`, `Money` arithmetic, and `EmailAddress` validation cannot be bypassed by infrastructure code.
4. **Clear boundaries** — Each project has a single responsibility and a well-defined public surface.
