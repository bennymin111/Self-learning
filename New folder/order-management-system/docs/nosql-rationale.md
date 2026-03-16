# NoSQL Database Rationale

This project uses three categories of NoSQL data stores, each chosen for a specific access pattern that relational databases handle less naturally.

---

## 1. Document Database — MongoDB

**Used for:** Orders, Customers, Products (primary data store)

**Implementation:** `Oms.Infrastructure/Persistence/` — `MongoDbContext`, `OrderRepository`, `CustomerRepository`, `ProductRepository`

### Why MongoDB Fits Orders

| Characteristic | MongoDB Approach | Relational Alternative |
|----------------|-----------------|----------------------|
| **Flexible schema** | An order document embeds its items array directly — no join table needed | Requires `orders` + `order_items` tables with a foreign key join |
| **Embedded sub-documents** | `Order.Items[]` contains `OrderItem` objects inline, matching the domain model 1:1 | `ORDER BY` + `GROUP BY` or ORM eager-loading to reconstruct the aggregate |
| **Query by aggregate** | `FindAsync(filter)` returns the complete order in one round-trip | `SELECT ... JOIN ... WHERE` across multiple tables |
| **Schema evolution** | Adding a field (e.g., `DiscountCode`) requires no migration — documents are schema-flexible | Requires `ALTER TABLE` migration and deployment coordination |
| **Write patterns** | `ReplaceOneAsync` atomically updates the entire order document | Multi-row `UPDATE` or transaction across tables |

### Order Document Shape

```json
{
  "_id": "a1b2c3d4",
  "customerId": "cust-001",
  "items": [
    { "productId": "prod-1", "productName": "Widget", "quantity": 2, "unitPrice": { "amount": 29.99, "currency": "ZAR" } },
    { "productId": "prod-2", "productName": "Gadget", "quantity": 1, "unitPrice": { "amount": 49.99, "currency": "ZAR" } }
  ],
  "status": "Confirmed",
  "shippingAddress": { "street": "10 Main Rd", "city": "Cape Town", "province": "Western Cape", "postalCode": "8001", "country": "ZA" },
  "totalAmount": 109.97,
  "createdAt": "2026-03-15T10:00:00Z",
  "updatedAt": "2026-03-15T10:05:00Z"
}
```

The entire aggregate is one document. No joins. No N+1 queries.

### When Relational Would Be Better

- Complex cross-entity reporting (e.g., "total revenue per product per month across all customers") — SQL window functions and joins excel here.
- Strong referential integrity requirements — MongoDB does not enforce foreign keys.
- Multi-document ACID transactions (MongoDB supports them but they add latency and complexity).

---

## 2. Key-Value Store — Redis

**Used for:** Caching, session data, pub/sub messaging

**Implementation:** `Oms.Infrastructure/Caching/RedisCacheService.cs`

### Why Redis Fits Caching

| Use Case | Redis Approach | Relational Alternative |
|----------|---------------|----------------------|
| **Cache frequently-read data** | `StringGetAsync(key)` — O(1) lookup, sub-millisecond latency | `SELECT` query hitting disk, even with indexes |
| **TTL-based expiration** | `StringSetAsync(key, value, expiration)` — automatic cleanup | Manual `WHERE expires_at < NOW()` cleanup job |
| **Atomic operations** | `KeyDeleteAsync`, `KeyExistsAsync` — built-in atomicity | Requires explicit transactions |
| **Session storage** | Key = session ID, Value = serialized user state | Session table with frequent writes and reads |

### Cache Strategy in This Project

The `ICacheService` interface defines four operations:

```csharp
Task<T?> GetAsync<T>(string key, CancellationToken ct);
Task SetAsync<T>(string key, T value, TimeSpan? expiration, CancellationToken ct);
Task RemoveAsync(string key, CancellationToken ct);
Task<bool> ExistsAsync(string key, CancellationToken ct);
```

Values are JSON-serialized and stored as Redis strings. This keeps the interface simple while supporting any serializable type.

### Pub/Sub Potential

Redis also supports pub/sub messaging, which could be used alongside or instead of RabbitMQ for lightweight event broadcasting. The `IMessageBus` abstraction makes this swap trivial.

### When Relational Would Be Better

- Data that requires querying by multiple fields (Redis is key-based, not query-based).
- Data relationships and joins.
- Data that must survive Redis restarts without persistence configuration.

---

## 3. Graph Database — Conceptual (In-Memory)

**Used for:** Product recommendations ("customers who bought X also bought Y")

**Implementation:** `Oms.Infrastructure/Graph/InMemoryGraphService.cs`

### Why Graph Traversal Fits Recommendations

| Characteristic | Graph Approach | Relational Alternative |
|----------------|---------------|----------------------|
| **Relationship traversal** | BFS from a product node, following weighted edges | Multi-level self-joins or recursive CTEs |
| **Variable depth** | `GetRecommendations(nodeId, maxDepth)` — configurable traversal depth | Each additional depth level adds another JOIN |
| **Weighted scoring** | Edge weights accumulate along paths — strongly connected nodes rank higher | Requires aggregation across join results |
| **Performance at depth** | O(V + E) BFS regardless of depth | JOIN cost multiplies with each level |

### Current In-Memory Implementation

The `InMemoryGraphService` uses a `Dictionary<string, List<(string NodeId, double Weight)>>` adjacency list:

- `AddNode(nodeId)` — registers a product/customer in the graph
- `AddEdge(fromId, toId, weight)` — creates a bidirectional weighted edge (e.g., "customer bought both products")
- `GetRecommendations(nodeId, maxDepth)` — BFS traversal, returns nodes ordered by descending accumulated weight

This is suitable for development and small datasets. For production scale:

### When to Use Neo4j

- **Large graph** — millions of nodes and edges where in-memory storage is impractical
- **Complex traversals** — Cypher query language handles multi-hop patterns more expressibly than manual BFS
- **Persistent graph** — when the graph must survive restarts without rebuilding from the primary store
- **Concurrent writes** — Neo4j provides ACID transactions on graph mutations

### When Relational Would Be Better

- Simple one-level lookups ("get all products in category X") — a SQL `WHERE` clause is simpler than a graph traversal.
- Tabular reporting — graph databases are not designed for aggregation and pivoting.
- When the dataset is small enough that a SQL self-join performs adequately.

---

## Summary

| Store | Category | Primary Use | Key Advantage |
|-------|----------|-------------|---------------|
| MongoDB | Document | Orders, Customers, Products | Schema flexibility, embedded aggregates |
| Redis | Key-Value | Caching, sessions | Sub-millisecond O(1) reads, TTL expiration |
| In-Memory Graph | Graph | Product recommendations | Efficient multi-hop traversal with weighted scoring |

The `Oms.Domain` layer defines interfaces (`IOrderRepository`, `ICacheService`, `IGraphService`) without knowing which database implements them. This means switching from MongoDB to PostgreSQL, or from in-memory graph to Neo4j, only requires a new class in `Oms.Infrastructure`.
