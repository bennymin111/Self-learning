# Lean Principles in Architecture Decisions

This document maps the seven Lean Software Development principles to specific architecture and design decisions in the Order Management System.

---

## 1. Eliminate Waste

**Principle:** Remove anything that does not add value to the customer.

**Architecture decisions:**

- **No unnecessary abstractions.** The project does not use a generic repository base class (`BaseRepository<T>`) or a Unit of Work wrapper around MongoDB. Each repository (`OrderRepository`, `CustomerRepository`, `ProductRepository`) implements only the methods its service needs. There is no `IRepository<T>.GetPagedAsync()` method sitting unused.

- **Manual mappers instead of AutoMapper.** The `Mapping/` folder contains hand-written mapping functions (`OrderMapper`, `CustomerMapper`, `ProductMapper`). These are explicit, debuggable, and contain no reflection overhead. Each mapper maps exactly the fields needed — no wasted cycles mapping unused properties.

- **InMemoryMessageBus for development.** Running RabbitMQ is unnecessary during local development. The in-memory implementation (`InMemoryMessageBus.cs`) avoids the waste of running infrastructure that is not needed.

- **No premature microservices.** The project is a modular monolith. Splitting into microservices before there is a scaling or deployment need would add network latency, distributed transaction complexity, and operational overhead — all waste.

---

## 2. Build Quality In

**Principle:** Prevent defects rather than finding them later.

**Architecture decisions:**

- **Domain validation in Value Objects.** `Money` throws `InvalidOperationException` if you attempt to add amounts with different currencies. `EmailAddress` validates format with a compiled regex at construction time. Invalid state cannot exist because the constructor enforces the invariant.

  ```csharp
  // Money — prevents currency mismatch at the point of creation
  public static Money operator +(Money left, Money right)
  {
      if (!string.Equals(left.Currency, right.Currency, ...))
          throw new InvalidOperationException(...);
  }
  ```

- **Order status transitions.** The `Order` entity enforces valid status transitions (`Pending → Confirmed → Shipped → Delivered`). Invalid transitions throw rather than silently succeeding. This mirrors the frontend `Order.prototype.updateStatus` which validates against a transition map.

- **[Flags] enums for type safety.** `OrderStatusFlags` and `Permission` use bitwise flags instead of string arrays. The compiler prevents typos, and bitwise operations (`ReadyForShipment = PaymentReceived | InventoryReserved | Packed`) make combined state checks explicit and verifiable.

- **Test Builders.** `OrderBuilder`, `CustomerBuilder`, `ProductBuilder` in the test project create valid entities by default. Tests only override the fields they care about, reducing the chance of tests failing due to unrelated validation.

---

## 3. Create Knowledge

**Principle:** Capture and share what the team learns.

**Architecture decisions:**

- **Documentation in `docs/`.** Architecture decisions, NoSQL rationale, async patterns, microservice boundaries, and computer architecture concepts are documented with code references. These documents explain *why*, not just *what*.

- **Clear naming conventions.** Interface names like `IMessageBus`, `ICacheService`, `IGraphService` communicate their purpose. Implementation names like `InMemoryMessageBus` vs `RabbitMqMessageBus` make the trade-off visible.

- **Patterned frontend code.** Each JavaScript file in `frontend/src/patterns/` opens with a comment explaining the pattern and when to use it. The test file (`tests/patterns.test.js`) serves as executable documentation — 35 tests demonstrating how each pattern behaves.

- **XML documentation.** Infrastructure classes like `InMemoryGraphService` include `<summary>` comments explaining the data structure (adjacency list) and algorithm (BFS with weighted scoring).

---

## 4. Defer Commitment

**Principle:** Delay irreversible decisions until the last responsible moment.

**Architecture decisions:**

- **IMessageBus abstraction.** The domain defines `IMessageBus` as an interface. The decision of whether to use RabbitMQ, Azure Service Bus, Kafka, or an in-memory bus is deferred to `DependencyInjection.cs`. Swapping implementations is a one-line change:

  ```csharp
  // Current: in-memory for development
  services.AddSingleton<IMessageBus, InMemoryMessageBus>();

  // Future: RabbitMQ for production
  services.AddSingleton<IMessageBus, RabbitMqMessageBus>();
  ```

- **IGraphService abstraction.** The recommendation engine interface does not commit to Neo4j, Dgraph, or any specific graph database. The current `InMemoryGraphService` is sufficient for small datasets. The interface allows swapping to a persistent graph DB when the dataset outgrows memory.

- **ICacheService abstraction.** While Redis is currently used, the cache interface does not expose Redis-specific features (pub/sub, streams, sorted sets). If the project moves to Memcached or a distributed cache, only the implementation changes.

- **Modular monolith → microservices.** The service boundaries (Order, Customer, Inventory) are defined in code but deployed as one process. The decision to split into separate deployable services is deferred until scaling or team structure demands it.

---

## 5. Deliver Fast

**Principle:** Deliver working software in small increments.

**Architecture decisions:**

- **Monolith-first deployment.** A single `dotnet run` starts the entire backend. `docker compose up` provides all infrastructure. No Kubernetes manifests, no service mesh, no distributed tracing setup needed to get a working system.

- **Vite for frontend.** Hot module replacement (HMR) provides sub-second feedback during frontend development. `vitest run` executes 35 tests in ~135ms.

- **Convention-based API.** `app.MapControllers()` + `AddControllers()` wires up all endpoints. Adding a new endpoint requires only a new controller method — no manual route registration.

- **InMemoryMessageBus removes infrastructure dependency.** Developers can work on message-driven features without running RabbitMQ locally. The messages still go through serialization/deserialization to catch JSON contract bugs early.

---

## 6. Respect People

**Principle:** Trust the team, give them autonomy, and create a sustainable pace.

**Architecture decisions:**

- **Clean code over clever code.** Repositories use straightforward MongoDB filter builders. No LINQ expression trees, no custom query DSLs. A developer new to the codebase can read `OrderRepository.GetByIdAsync` and understand it immediately.

- **Consistent patterns.** Every repository follows the same structure: constructor receives `MongoDbContext`, methods accept `CancellationToken`. Every service follows the same structure: constructor receives repositories and message bus via DI. Predictability reduces cognitive load.

- **Test patterns with builders.** The Builder pattern in tests (`OrderBuilder.WithCustomerId("c1").WithStatus(Confirmed).Build()`) reads like English. Tests are documentation that new team members can understand without context.

- **Typed errors over silent failures.** `Money` throws on currency mismatch. `EmailAddress` throws on invalid format. `Order.UpdateStatus` throws on invalid transitions. Developers get immediate, clear feedback rather than debugging subtle data corruption later.

---

## 7. Optimize the Whole

**Principle:** Optimize the entire value stream, not individual components.

**Architecture decisions:**

- **End-to-end testing capability.** The test projects cover domain logic (`Oms.Domain.Tests`), application orchestration (`Oms.Application.Tests`), and infrastructure (`Oms.Infrastructure.Tests`). The frontend tests cover all 7 patterns. This ensures changes at any layer are verified.

- **Observability through the middleware pipeline.** ASP.NET Core's middleware pipeline (`UseHttpsRedirection`, `UseAuthorization`, `MapControllers`) provides a single place to add logging, metrics, and tracing that covers all requests — not just individual endpoints.

- **CancellationToken propagation end-to-end.** The token flows from the HTTP request through the controller, service, repository, and into the MongoDB/Redis driver. Cancelling at any point (client disconnect, timeout) cleans up the entire chain. No wasted work at any layer.

- **Shared domain model.** The frontend `Order` constructor and the backend `Order` entity enforce the same status transition rules. The frontend `Validator` and the backend `EmailAddress` value object validate the same email pattern. Consistency across the stack prevents edge cases where the frontend accepts data the backend rejects.

- **Docker Compose for the full stack.** `docker-compose.yml` defines MongoDB, Redis, and RabbitMQ as a single declarative unit. The entire infrastructure is reproducible — no "works on my machine" issues. Adding a new service (e.g., Elasticsearch for search) is one block in the YAML file.
