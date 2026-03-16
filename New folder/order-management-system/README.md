# Order Management System

A full-stack order management system demonstrating Clean Architecture, NoSQL data stores, async patterns, and JavaScript design patterns.

## Tech Stack

| Layer | Technology |
|-------|-----------|
| Backend | .NET 10, ASP.NET Core, C# |
| Primary DB | MongoDB 7 (document store) |
| Cache | Redis 7.4 |
| Messaging | RabbitMQ 3.13 / In-Memory (swappable) |
| Frontend | Vanilla JavaScript, Vite |
| Testing | xUnit (.NET), Vitest (JS) |
| Infrastructure | Docker Compose |

## How to Run

### 1. Start Infrastructure (MongoDB, Redis, RabbitMQ)

```bash
docker compose up -d
```

### 2. Run the Backend API

```bash
cd src/Oms.Api
dotnet run
```

The API starts at `https://localhost:5219`.

### 3. Run the Frontend

```bash
cd frontend
npm install
npm run dev
```

The frontend starts at `http://localhost:5173`.

### 4. Run Tests

```bash
# Backend tests
dotnet test

# Frontend tests
cd frontend
npm test
```

## Project Structure

```
order-management-system/
├── src/
│   ├── Oms.Domain/           # Entities, Value Objects, Enums, Interfaces
│   ├── Oms.Application/      # Services, DTOs, Mappers, Contracts
│   ├── Oms.Infrastructure/   # MongoDB, Redis, RabbitMQ, Graph implementations
│   └── Oms.Api/              # Controllers, Program.cs (composition root)
├── tests/
│   ├── Oms.Domain.Tests/     # Domain unit tests with Builders
│   ├── Oms.Application.Tests/
│   └── Oms.Infrastructure.Tests/
├── frontend/
│   ├── src/patterns/         # 7 JavaScript design patterns
│   ├── src/components/       # UI components
│   └── tests/                # Vitest pattern tests
├── docs/                     # Architecture and design documentation
├── docker-compose.yml
└── README.md
```

## Concept-to-File Mapping

### C# / .NET Concepts

| Concept | File(s) |
|---------|---------|
| Clean Architecture layers | `src/Oms.Domain/`, `src/Oms.Application/`, `src/Oms.Infrastructure/`, `src/Oms.Api/` |
| Entities & Aggregates | `src/Oms.Domain/Entities/Order.cs`, `Customer.cs`, `Product.cs`, `OrderItem.cs` |
| Value Objects (record, operator overload) | `src/Oms.Domain/ValueObjects/Money.cs`, `EmailAddress.cs`, `Address.cs` |
| Enums | `src/Oms.Domain/Enums/OrderStatus.cs` |
| Flags Enums (bitwise) | `src/Oms.Domain/Enums/OrderStatusFlags.cs`, `Permission.cs` |
| Domain Events | `src/Oms.Domain/Events/OrderCreatedEvent.cs`, `OrderStatusChangedEvent.cs` |
| Repository Pattern | `src/Oms.Domain/Interfaces/IOrderRepository.cs` → `src/Oms.Infrastructure/Persistence/OrderRepository.cs` |
| Dependency Injection | `src/Oms.Infrastructure/DependencyInjection.cs`, `src/Oms.Api/Program.cs` |
| Async/Await + CancellationToken | `src/Oms.Application/Services/OrderService.cs`, all repositories |
| MongoDB (Document DB) | `src/Oms.Infrastructure/Persistence/MongoDbContext.cs`, `OrderRepository.cs` |
| Redis (Key-Value Cache) | `src/Oms.Infrastructure/Caching/RedisCacheService.cs` |
| Message Bus (Pub/Sub) | `src/Oms.Infrastructure/Messaging/InMemoryMessageBus.cs`, `RabbitMqMessageBus.cs` |
| Graph Data Structure (BFS) | `src/Oms.Infrastructure/Graph/InMemoryGraphService.cs` |
| Generated Regex | `src/Oms.Domain/ValueObjects/EmailAddress.cs` |
| Builder Pattern (tests) | `tests/Oms.Domain.Tests/Builders/OrderBuilder.cs`, `CustomerBuilder.cs`, `ProductBuilder.cs` |
| DTOs and Mappers | `src/Oms.Application/DTOs/`, `src/Oms.Application/Mapping/` |

### JavaScript Concepts

| Concept | File |
|---------|------|
| Constructor Pattern (`new`, prototype) | `frontend/src/patterns/constructor-order.js` |
| Factory Pattern (no `new`, switch) | `frontend/src/patterns/factory-notification.js` |
| Class Pattern (ES6, private fields, static) | `frontend/src/patterns/class-customer.js` |
| Prototype Pattern (`Object.create()`) | `frontend/src/patterns/prototype-validator.js` |
| Object.create Config Inheritance | `frontend/src/patterns/object-create-config.js` |
| Module Pattern (IIFE, closure) | `frontend/src/patterns/module-api-client.js` |
| Singleton Pattern (frozen instance) | `frontend/src/patterns/singleton-store.js` |
| Component rendering | `frontend/src/components/order-list.js`, `order-form.js` |

### Documentation

| Topic | File |
|-------|------|
| Clean/Onion Architecture | `docs/architecture.md` |
| NoSQL Database Rationale | `docs/nosql-rationale.md` |
| Async/Await Patterns | `docs/async-patterns.md` |
| Microservices Boundaries | `docs/microservices-boundaries.md` |
| Computer Architecture & Threading | `docs/computer-architecture.md` |
| Lean Principles Mapping | `LEAN.md` |

## Architecture Overview

The backend follows **Clean Architecture** with four layers. Dependencies point inward:

```
Api → Infrastructure → Application → Domain
```

- **Domain** has zero external dependencies. Contains entities, value objects, and interface definitions.
- **Application** orchestrates use cases via services. Depends only on Domain.
- **Infrastructure** implements interfaces with MongoDB, Redis, RabbitMQ, and in-memory graph.
- **Api** is the composition root that wires everything together via dependency injection.

The frontend demonstrates seven JavaScript object creation and design patterns, each in its own module with a corresponding test suite (35 tests).

See `docs/architecture.md` for the full architectural breakdown.
