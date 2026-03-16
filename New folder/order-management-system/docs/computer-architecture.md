# Computer Architecture: Threading, Processes, and Async

This document explains how operating system concepts (threads, processes, CPU cores) relate to .NET's async/await model used in this project.

---

## Threads vs Processes

### Process

A process is an isolated instance of a running program. It has its own:
- **Virtual address space** — memory is isolated from other processes
- **File handles, sockets** — I/O resources
- **At least one thread** (the main thread)

When you run `dotnet run` for the OMS API, the OS creates a process. This process cannot accidentally corrupt another process's memory.

### Thread

A thread is a unit of execution **within** a process. Multiple threads share:
- The process's memory space (heap, static variables)
- File descriptors and network connections

But each thread has its own:
- **Stack** — local variables, method call frames (~1 MB per thread on .NET)
- **Instruction pointer** — tracks where execution is in the code
- **Thread-local storage**

The OMS API process runs many threads: the main thread, thread pool worker threads, and I/O completion port threads.

---

## The .NET Thread Pool

.NET maintains a **thread pool** — a pre-allocated set of threads that are reused across requests.

```
┌─────────────────────────────────────────────┐
│              .NET Thread Pool                │
│                                             │
│  ┌────────┐ ┌────────┐ ┌────────┐          │
│  │Thread 1│ │Thread 2│ │Thread 3│  ...      │
│  └────┬───┘ └────┬───┘ └────┬───┘          │
│       │          │          │               │
│  Processing   Processing   Idle             │
│  Request A    Request B    (available)      │
│                                             │
└─────────────────────────────────────────────┘
```

**Why a pool?**
- Creating a thread takes ~1ms and ~1MB of stack memory
- With 10,000 concurrent requests, creating 10,000 threads would use ~10GB just for stacks
- The thread pool reuses a small number of threads (typically matching CPU core count for worker threads)

**How ASP.NET Core uses it:**
1. A request arrives
2. A thread pool thread is assigned to handle it
3. The controller action runs on that thread
4. When `await` is hit (e.g., database query), the thread is **returned to the pool**
5. When the I/O completes, a (possibly different) thread pool thread picks up the continuation

---

## How async/await Does NOT Create New Threads for I/O

This is the most misunderstood aspect of async in .NET.

### What Happens During `await _collection.FindAsync(filter, ct)`

```
Thread Pool Thread #5                    Operating System
        │                                      │
        ├── FindAsync() called                 │
        ├── MongoDB driver sends TCP packet ──►│
        ├── Registers I/O completion callback  │
        ├── Returns incomplete Task             │
        ├── *** THREAD RELEASED TO POOL ***    │
        │                                      │
        │   (Thread #5 now handles Request B)  │
        │                                      │
        │                        ◄── TCP response arrives
        │                        I/O completion port signals .NET
        │                                      │
Thread Pool Thread #8 (any available thread)   │
        ├── Picks up continuation               │
        ├── Deserializes MongoDB response       │
        ├── Returns Order object                │
```

**Key insight:** Between sending the TCP packet and receiving the response, **zero threads are consumed**. The operating system's I/O completion port handles the notification. This is how a server with 8 threads can handle thousands of concurrent database queries.

### Contrast with Synchronous (Blocking) I/O

```
Thread Pool Thread #5
        │
        ├── Find() called (synchronous)
        ├── MongoDB driver sends TCP packet
        ├── *** THREAD BLOCKED — waiting ***
        ├── ... 5ms passes ...
        ├── ... 10ms passes ...
        ├── TCP response arrives
        ├── Deserializes MongoDB response
        ├── Returns Order object
```

The thread is **wasted** during the entire network round-trip. With 100 concurrent requests each taking 10ms, you need 100 threads just to avoid queuing.

---

## CPU Cores and Task.Run for CPU-Bound Work

### CPU Cores

A CPU core can execute one thread at a time (ignoring hyper-threading). A 4-core machine can run 4 threads truly in parallel.

If you have CPU-bound work (e.g., the BFS graph traversal in `InMemoryGraphService.GetRecommendations`), the work runs on a CPU core. Using `async/await` alone does not help because the work needs the CPU — there is no I/O to wait for.

### Task.Run

`Task.Run` offloads CPU-bound work to a thread pool thread:

```csharp
// Without Task.Run — blocks the request thread during BFS
var recommendations = graphService.GetRecommendations(productId, 3);

// With Task.Run — runs BFS on a pool thread, freeing the request thread
var recommendations = await Task.Run(() =>
    graphService.GetRecommendations(productId, 3), ct);
```

**When to use Task.Run:**
- CPU-bound work that takes more than ~50ms
- In ASP.NET Core, this is rarely needed because the request is already on a pool thread
- More useful in UI applications (WPF, WinForms) where the UI thread must remain responsive

**When NOT to use Task.Run:**
- For I/O operations — `async/await` already handles this without consuming a thread
- Wrapping an already-async method in `Task.Run` wastes a thread

---

## Context Switching

When the OS switches a CPU core from executing Thread A to Thread B:

1. **Save Thread A's state** — registers, instruction pointer, stack pointer → stored in Thread Control Block
2. **Load Thread B's state** — restore registers, instruction pointer, stack pointer from Thread B's control block
3. **Flush/reload CPU caches** — L1/L2 caches may need to reload data for the new thread

**Cost:** ~1-10 microseconds per context switch. This seems tiny, but:
- 10,000 threads competing for 8 cores = constant context switching
- Cache misses from switching compound the cost
- Each thread's 1MB stack increases memory pressure

**How async/await reduces context switching:**
- Fewer threads needed → fewer threads competing for cores
- A server handling 1,000 concurrent I/O requests might only need 8-16 threads
- Without async, the same server would need 1,000+ threads, causing massive context switching overhead

---

## Summary

| Concept | Role in the OMS |
|---------|----------------|
| Process | The `dotnet run` OMS API process — isolated memory space |
| Thread | Thread pool threads handle HTTP requests and I/O completions |
| Thread Pool | Reuses ~8-16 threads for thousands of concurrent requests |
| async/await (I/O) | Releases thread during MongoDB/Redis/RabbitMQ waits — no thread consumed |
| Task.Run (CPU) | Offloads BFS graph traversal to pool thread (if needed) |
| Context switching | Minimized by async — fewer threads means less switching overhead |
| I/O Completion Port | OS mechanism that notifies .NET when I/O finishes — no polling, no blocked threads |
