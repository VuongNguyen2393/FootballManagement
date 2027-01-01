# FootballManagement - Project Context

> Source of truth for the 90-day learning project.
>
> > Last updated: 2026-12-28 (Day 7 completed).
>
> IMPORTANT:
> This document records verified implementation, learning progress,
> architectural decisions, and project history.
>
> When this document conflicts with actual source code,
> the current source code takes precedence.

---

## 1. Project Overview

Project: FootballManagement

Description:
A hands-on Football Management System developed as part of
a 90-day backend development learning challenge.

Learning objectives:

- ASP.NET Core / .NET
- Backend Development
- System Design
- AWS
- Software Architecture
- Database Design
- Production-ready development practices

Learning schedule:

- Start date: 2026-12-22
- End date: 2027-03-21
- Duration: 90 days
- Daily commitment: 45 minutes

Development environment:

- MacBook Pro M1 Pro
- .NET 10
- ASP.NET Core Minimal API
- Entity Framework Core
- SQLite
- Git / GitHub

GitHub Repository:
https://github.com/VuongNguyen2393/FootballManagement

Solution:
FootballManagement.slnx

---

## 2. Current Architecture

The project currently follows a layered architecture
inspired by Clean Architecture.

Layers:

1. FootballManagement.API
2. FootballManagement.Application
3. FootballManagement.Domain
4. FootballManagement.Infrastructure

Responsibilities:

### Domain

Contains core business entities.

Current entity:

- Player

The Domain layer should remain independent of
infrastructure-specific implementation details.

### Application

Contains:

- Service interfaces
- Service implementations
- Repository interfaces
- Application/business logic

Current components:

- IPlayerRepository
- IPlayerService
- PlayerService

### Infrastructure

Contains:

- EF Core DbContext
- Repository implementations
- Database migrations
- Persistence-related code

Current components:

- FootballDbContext
- PlayerRepository
- InMemoryPlayerRepository

### API

Contains:

- Application startup configuration
- Dependency Injection registration
- HTTP endpoints
- Middleware configuration
- HTTP response handling

Current API implementation uses Minimal APIs.

---

## 3. Project Structure

Last verified structure from Day 5 context:

FootballManagement/
|
|-- Data/
| |-- football.db
|
|-- FootballManagement.API/
| |-- Program.cs
| |-- appsettings.json
| |-- appsettings.Development.json
| |-- FootballManagement.API.csproj
|
|-- FootballManagement.Application/
| |-- Repositories/
| | |-- IPlayerRepository.cs
| |
| |-- Services/
| | |-- IPlayerService.cs
| | |-- PlayerService.cs
| |
| |-- Class1.cs
| |-- FootballManagement.Application.csproj
|
|-- FootballManagement.Domain/
| |-- Entities/
| | |-- Player.cs
| |
| |-- Class1.cs
| |-- FootballManagement.Domain.csproj
|
|-- FootballManagement.Infrastructure/
| |-- Persistence/
| | |-- FootballDbContext.cs
| |
| |-- Repositories/
| | |-- PlayerRepository.cs
| | |-- InMemoryPlayerRepository.cs
| |
| |-- Migrations/
| | |-- 20261225141812_InitialCreate.cs
| | |-- 20261225141812_InitialCreate.Designer.cs
| | |-- FootballDbContextModelSnapshot.cs
| |
| |-- Class1.cs
| |-- FootballManagement.Infrastructure.csproj
|
|-- .gitignore
|-- FootballManagement.slnx
|-- PROJECT_CONTEXT.md
|-- LessonAndLearn.md

Notes:

- Generated build output is omitted.
- This structure has not been fully reverified after Day 6.
- Class1.cs files should be inspected before removal.
- Do not assume additional files or components exist.

---

## 4. Current Domain Model

Entity:

FootballManagement.Domain.Entities.Player

Properties:

```csharp
public int Id { get; set; }

public string Name { get; set; } = string.Empty;

public string Position { get; set; } = string.Empty;
```

EF Core recognizes Id as the primary key by convention.

No additional entities have been confirmed.

---

## 5. Current Application Contracts

### IPlayerRepository

Current method:

```csharp
List<Player> GetAll();
```

### IPlayerService

Current method:

```csharp
List<Player> GetPlayers();
```

### PlayerService

Constructor dependency:

```csharp
PlayerService(IPlayerRepository repository)
```

Current behavior:

GetPlayers() delegates to:

```csharp
_repository.GetAll();
```

These are the last verified signatures.

IMPORTANT:

These interfaces are NOT permanently fixed.

They may be refactored when appropriate for future lessons,
such as asynchronous programming, CRUD operations,
pagination, or improved application design.

Before proposing a refactor:

1. Inspect the current implementation.
2. Explain why the change is beneficial.
3. Identify affected components.
4. Discuss the change with the user.
5. Implement and test the agreed change.

Avoid introducing incompatible changes without explanation.

---

## 6. Persistence Implementation

Database:
SQLite

ORM:
Entity Framework Core

DbContext:

```csharp
FootballDbContext : DbContext
```

Constructor:

```csharp
FootballDbContext(
    DbContextOptions<FootballDbContext> options)
```

DbSet:

```csharp
DbSet<Player> Players
```

### Current Repository Implementation

PlayerRepository implements IPlayerRepository.

Current GetAll():

```csharp
public List<Player> GetAll()
{
    return _context.Players
        .AsNoTracking()
        .ToList();
}
```

AsNoTracking() was introduced during Day 5.

Reason:

- GET operations do not modify entities.
- Change tracking is unnecessary for read-only queries.
- Disabling tracking can reduce tracking overhead.

### InMemory Repository

InMemoryPlayerRepository remains in source code.

It is not the active repository implementation
registered in Dependency Injection.

Its previously observed sample data contains
duplicate Id = 2.

### Database Location

Database file:

Data/football.db

Location:
Repository root Data directory.

This location was selected by the user.

The exact connection string and runtime path resolution
have not been independently inspected.

Do not assume database configuration solely from
the directory structure.

### EF Core Migration

Initial migration:

20261225141812_InitialCreate

The user confirmed:

- Migration created successfully.
- Database update executed successfully.
- API successfully queried SQLite.

---

## 7. Dependency Injection

Last verified registrations:

```csharp
builder.Services.AddDbContext<FootballDbContext>(
    options => options.UseSqlite(
        builder.Configuration.GetConnectionString(
            "DefaultConnection"
        )
    )
);

builder.Services.AddScoped<IPlayerService, PlayerService>();

builder.Services.AddScoped<IPlayerRepository, PlayerRepository>();
```

Current implementation uses Scoped services.

DI concepts already studied:

- Dependency Injection
- Dependency Inversion Principle
- Interface-based dependencies
- Repository Pattern
- Service registration

Detailed comparison of:

- Transient
- Scoped
- Singleton

is proposed for Day 7.

---

## 8. Current API

Confirmed endpoint:

GET /api/players

Request flow:

HTTP Request
|
v
ASP.NET Core Middleware Pipeline
|
v
API Endpoint
|
v
IPlayerService
|
v
PlayerService
|
v
IPlayerRepository
|
v
PlayerRepository
|
v
FootballDbContext
|
v
SQLite

Successful response:

HTTP 200 OK

Response body:
JSON array of players.

The user confirmed this endpoint continued
working correctly after Day 6 changes.

No additional production endpoints are confirmed.

---

## 9. Global Exception Handling

Implemented during Day 6.

Purpose:

- Handle unhandled exceptions from downstream
  HTTP pipeline components.
- Return consistent HTTP error responses.
- Avoid exposing internal exception details.
- Separate HTTP error handling from
  business and persistence logic.

Implementation location:

FootballManagement.API/Program.cs

Confirmed implementation pattern:

```csharp
app.UseExceptionHandler(errorApp =>
{
    errorApp.Run(async context =>
    {
        context.Response.StatusCode =
            StatusCodes.Status500InternalServerError;

        await Results.Problem(
            title: "Internal Server Error",
            detail: "An unexpected error occurred",
            statusCode: StatusCodes.Status500InternalServerError
        ).ExecuteAsync(context);
    });
});
```

Note:
This is the implementation pattern used during Day 6.
The final source file has not been independently
reopened after the user's changes.

The exception handler should be positioned
appropriately in the middleware pipeline.

### Verified Error Response

During Day 6, the user tested an endpoint
that deliberately threw an exception.

Observed response:

```json
{
  "type": "https://tools.ietf.org/html/rfc9110#section-15.6.1",
  "title": "Internal Server Error",
  "status": 500,
  "detail": "An unexpected error occurred"
}
```

The response did not expose the original
exception message.

### Temporary Test Endpoint

A temporary endpoint was introduced:

GET /api/test-error

Its purpose was to simulate an exception.

The user confirmed that this endpoint
was removed after testing.

It must not be treated as an existing endpoint
in future sessions.

### Regression Test

The user confirmed:

GET /api/players

continued returning correct data after
Global Exception Handling was introduced.

### Important Limitations

Global Exception Handling:

- Does not automatically fix the underlying error.
- Does not guarantee prevention of process crashes.
- Does not handle every possible background exception.
- Does not guarantee exception logging unless
  logging behavior is configured and verified.

Exception logging has not been independently verified.

---

## 10. Learning Progress

### Days 1-3

Topics studied:

- ASP.NET Core API fundamentals
- Dependency Injection
- Clean Architecture concepts
- Repository Pattern
- Dependency Inversion Principle
- Application and Infrastructure separation

Exact day-by-day topic mapping has not
been independently verified.

### Day 4: Entity Framework Core

Topics:

- EF Core fundamentals
- DbContext
- DbSet
- SQLite
- Primary Key conventions
- EF Core Migrations
- Database Update
- Dependency Injection integration

Hands-on:

- Configured EF Core with SQLite.
- Created InitialCreate migration.
- Updated database.
- Connected API to EF Core repository.
- Successfully queried database through API.
- Organized database under root Data directory.

### Day 5: EF Core Querying and Tracking

Topics:

- IQueryable vs IEnumerable
- Deferred Execution
- SQL Translation
- ToQueryString()
- Change Tracking
- AsNoTracking()
- DbContext Scoped Lifetime
- Identity Resolution

Verified SQL example:

```sql
SELECT "p"."Id", "p"."Name", "p"."Position"
FROM "Players" AS "p"
WHERE "p"."Position" = 'Forward'
```

Tracking experiment:

With AsNoTracking():
Tracked entities = 0

Without AsNoTracking():
Tracked entities = 1

The Players table contained one record
during this experiment.

Final implementation change:

```csharp
_context.Players.AsNoTracking().ToList();
```

The user confirmed the API continued
returning correct data.

### Day 6: HTTP Status Codes and Error Handling

Status:
COMPLETED

Completion date:
2026-12-27

Topics:

- HTTP Request and Response
- HTTP Status Codes
- Middleware
- HTTP Request Pipeline
- Middleware execution order
- Global Exception Handling
- Problem Details
- Exception Propagation
- Swallowing Exceptions
- API layer responsibilities

HTTP Status Codes studied:

200 OK
201 Created
400 Bad Request
404 Not Found
500 Internal Server Error

Key concepts:

1. Empty collection vs missing resource

GET /api/players

An empty collection can legitimately return:

200 OK
[]

GET /api/players/{id}

A valid ID that does not correspond to
an existing resource normally returns:

404 Not Found

2. Middleware

Middleware processes HTTP requests and responses
as part of the ASP.NET Core request pipeline.

Middleware can:

- Execute logic before the next component.
- Invoke the next component.
- Execute logic after the next component.
- Short-circuit request processing.

3. Middleware Execution Order

The user correctly identified:

A -> C -> E -> D -> B

for two nested middleware components
and an endpoint.

4. Exception Handling

Unhandled exceptions can propagate through
Application and API layers.

The API layer is responsible for converting
exceptions into appropriate HTTP responses.

5. Swallowing Exceptions

The user correctly explained that returning
an empty collection after catching a database
exception hides the error from upper layers.

Example of problematic code:

```csharp
catch (Exception)
{
    return new List<Player>();
}
```

This can incorrectly cause the API to return
200 OK instead of reporting a server failure.

6. Hands-on Results

Confirmed by user:

- Global Exception Handler implemented.
- HTTP 500 Problem Details response observed.
- Original exception message not exposed.
- GET /api/players regression test passed.
- Temporary test endpoint removed.

No interface or database schema changes
were reported during Day 6.

---

### Day 7: Dependency Injection Lifetimes

Status: COMPLETED

Completion date: 2026-12-28

Topics studied:

- Dependency Injection Lifetimes
- Transient Lifetime
- Scoped Lifetime
- Singleton Lifetime
- Service Resolution
- HTTP Request Scope
- EF Core DbContext Lifetime
- Captive Dependency
- Dependency Injection Scope Validation
- Constructor Injection and Object Lifetime

#### 1. Dependency Injection Lifetimes

ASP.NET Core provides three primary service lifetimes.

**Transient**

Registered using:

```csharp
builder.Services.AddTransient<TService>();
```

Behavior:

- A new instance is created every time the service is resolved.
- Multiple resolutions within the same HTTP request produce different instances.
- Transient does not mean one instance per HTTP request.

**Scoped**

Registered using:

```csharp
builder.Services.AddScoped<TService>();
```

Behavior:

- One instance is reused within the same dependency injection scope.
- ASP.NET Core normally creates a separate scope for each HTTP request.
- Different HTTP requests receive different scoped instances.

**Singleton**

Registered using:

```csharp
builder.Services.AddSingleton<TService>();
```

Behavior:

- One instance is reused throughout the lifetime of the DI container.
- Multiple HTTP requests can share the same instance.
- Singleton services must be designed with concurrency and thread safety in mind.

#### 2. Hands-on: Service Lifetime Experiment

A temporary diagnostic class was introduced:

```csharp
public class LifetimeTracker
{
    public Guid InstanceId { get; } = Guid.NewGuid();
}
```

A temporary endpoint was used to resolve the service twice:

```csharp
app.MapGet("/api/test-lifetime", (IServiceProvider provider) =>
{
    var first = provider.GetRequiredService<LifetimeTracker>();
    var second = provider.GetRequiredService<LifetimeTracker>();

    return Results.Ok(new
    {
        FirstInstance = first.InstanceId,
        SecondInstance = second.InstanceId,
        SameInstance = ReferenceEquals(first, second)
    });
});
```

The user confirmed successful hands-on verification of all three lifetimes.

Expected and verified behavior:

| Lifetime  | Same instance within request | Same instance across requests |
| --------- | ---------------------------- | ----------------------------- |
| Transient | No                           | No                            |
| Scoped    | Yes                          | No                            |
| Singleton | Yes                          | Yes                           |

Important qualification:

- These results describe the specific experiment.
- Transient instances are created on each resolution.
- Singleton instances are shared only within the same DI container lifetime.
- Restarting the application creates a new singleton instance.

#### 3. Captive Dependency

Captive Dependency occurs when a longer-lived service retains a shorter-lived dependency beyond its intended lifetime.

The project currently has the following dependency chain:

```text
PlayerService
    |
    v
PlayerRepository
    |
    v
FootballDbContext
```

The following configuration was tested:

```csharp
builder.Services.AddSingleton<IPlayerRepository, PlayerRepository>();
```

However, PlayerRepository depends on FootballDbContext.

FootballDbContext is registered using AddDbContext(), which uses Scoped lifetime by default.

This creates an invalid lifetime dependency when scope validation is enabled:

```text
Singleton PlayerRepository
    |
    v
Scoped FootballDbContext
```

The user confirmed that changing PlayerRepository to Singleton caused an error during the build/startup process.

The exact exception message and the precise failure stage were not captured.

Important technical distinction:

- The error may occur during DI container validation at builder.Build().
- It is not necessarily a C# compilation error.

Potential consequences of incorrectly capturing DbContext:

- Invalid service lifetime dependencies.
- Shared DbContext across unrelated requests.
- Concurrent access problems.
- Unexpected change tracking behavior.
- Incorrect resource lifetime management.

EF Core DbContext is not thread-safe.

#### 4. Singleton Depending on Transient

A Singleton service may depend on a Transient service.

Example:

```csharp
builder.Services.AddSingleton<PlayerService>();
builder.Services.AddTransient<PlayerRepository>();
```

If PlayerService receives PlayerRepository through constructor injection:

- PlayerRepository is created when PlayerService is constructed.
- PlayerService retains the injected repository reference.
- Subsequent resolutions of the Singleton PlayerService reuse the same repository.

Transient means a new instance is created per resolution, not per HTTP request.

A Transient dependency captured by a Singleton can effectively live as long as the Singleton.

This is an important lifetime design consideration.

#### 5. Final Dependency Injection Configuration

The original registration was restored:

```csharp
builder.Services.AddDbContext<FootballDbContext>(
    options => options.UseSqlite(
        builder.Configuration.GetConnectionString(
            "DefaultConnection"
        )
    )
);

builder.Services.AddScoped<IPlayerService, PlayerService>();

builder.Services.AddScoped<IPlayerRepository, PlayerRepository>();
```

This configuration remains appropriate for the current application design.

#### 6. Hands-on Results

Confirmed by user:

- Transient lifetime experiment completed.
- Scoped lifetime experiment completed.
- Singleton lifetime experiment completed.
- Instance identity behavior verified.
- Captive Dependency experiment produced an error.
- PlayerRepository registration restored to Scoped.
- GET /api/players worked normally after restoration.
- Temporary experimental code was cleaned up.

No permanent changes to application interfaces or database schema were reported.

No EF Core migration was required.

The final source files have not been independently reverified after cleanup.

#### 7. Key Learning Outcomes

1. Service lifetime controls instance creation and reuse.
2. Transient creates a new instance per resolution.
3. Scoped reuses an instance within one scope.
4. Singleton reuses an instance across scopes.
5. Dependency lifetime must be considered across the entire dependency chain.
6. A Singleton can capture a Transient dependency.
7. A Singleton must not directly capture a Scoped DbContext.
8. DbContext should normally follow a Scoped lifetime in ASP.NET Core web applications.
9. Dependency Injection validation can detect invalid lifetime dependencies.
10. Service lifetime decisions should prioritize correctness, resource management, and thread safety rather than simply minimizing object creation.

## 11. Architecture and Collaboration Decisions

The primary goal is consistent,
progressive learning across 90 days.

The project architecture is expected
to evolve as new concepts are introduced.

### Important User Preference

Do NOT treat existing interfaces,
method signatures, or architecture
as permanently immutable.

Instead:

1. Use PROJECT_CONTEXT.md to understand
   previous lessons and decisions.

2. Inspect the current code before
   proposing implementation changes.

3. Recommend improvements when they
   support learning or better design.

4. Explain the motivation, benefits,
   trade-offs, and impact of each change.

5. Discuss significant changes with
   the user before implementation.

6. Avoid silently replacing established
   implementations or introducing
   inconsistent architecture.

7. Preserve working behavior unless
   a change is explicitly agreed upon.

The goal is continuity, not rigidity.

### Current Architectural Principles

- Domain contains business entities.
- Application defines abstractions.
- Infrastructure implements persistence.
- API handles HTTP-specific concerns.
- Dependency Injection connects components.
- EF Core handles database access.
- Middleware handles cross-cutting HTTP concerns.

These principles can be revisited when
there is a clear technical or educational reason.

---

## 12. Learning Workflow

Each learning day should follow:

### Start

1. Read PROJECT_CONTEXT.md.
2. Inspect current relevant source code.
3. Review the previous day's progress.
4. Identify the next learning objective.

### Learning

1. Explain the concept simply.
2. Connect the concept to FootballManagement.
3. Ask a short quiz.
4. Let the user explain their reasoning.
5. Review the answer.
6. Introduce a focused hands-on exercise.
7. Let the user implement the change.
8. Test the actual behavior.
9. Explain why the implementation works.

Avoid overwhelming the user with
multiple unrelated changes at once.

### Finish

1. Summarize verified learning outcomes.
2. Record actual code changes.
3. Record tests that passed.
4. Document unresolved issues.
5. Update PROJECT_CONTEXT.md.
6. Update LessonAndLearn.md.
7. Review Git changes.
8. Commit and push when ready.

### Documentation Preferences

PROJECT_CONTEXT.md:

- Accumulative project context.
- Updated after each learning day.
- Preserves important historical decisions.
- Used to restore context across chat sessions.

LessonAndLearn.md:

- Written in Vietnamese.
- Contains detailed notes for the current day.
- Overwritten each day instead of appended.
- Previous versions can be reviewed through Git history.

Copilot should provide Markdown content
directly in chat for the user to copy.

Do not generate downloadable files
unless explicitly requested.

---

## 13. Verification and Safety Rules

- Do not claim source code was inspected
  unless it was actually accessed.
- Do not assume a Git commit was created.
- Do not claim tests passed without evidence.
- Do not invent unimplemented components.
- Do not assume configuration values.
- Do not expose secrets.
- Review staged changes before committing.
- Avoid committing local database files
  unless intentionally required.
- Avoid committing credentials or tokens.

Current items requiring future verification:

- Latest Git commit and push status.
- Current .csproj package references.
- Actual connection string configuration.
- Full Program.cs after Day 6.
- Existing .gitignore rules.
- Exception logging behavior.
- Unused Class1.cs files.
- API launch environment.

---

## 14. Next Session: Day 8

Proposed topic:

Asynchronous Programming in .NET

Main concepts:

- Synchronous vs Asynchronous Programming
- Task and Task<T>
- async / await
- I/O-bound vs CPU-bound operations
- Thread Pool fundamentals
- Asynchronous database operations
- EF Core ToListAsync()
- Why async improves scalability
- Common async/await mistakes

Learning objectives:

1. Understand how asynchronous programming works in .NET.
2. Explain why async/await is useful for I/O-bound operations.
3. Understand the relationship between Task, threads, and asynchronous execution.
4. Identify blocking operations in the current FootballManagement implementation.
5. Evaluate whether repository and service interfaces should be refactored to asynchronous methods.

Proposed hands-on:

- Compare synchronous and asynchronous execution.
- Experiment with Task.Delay().
- Observe execution behavior using logging.
- Inspect current synchronous repository methods.
- Discuss the impact of introducing async methods.

Important:

Do not automatically refactor existing interfaces.

Before changing IPlayerRepository or IPlayerService:

1. Inspect the latest source code.
2. Explain the motivation for asynchronous operations.
3. Identify affected components.
4. Discuss trade-offs.
5. Agree on the implementation approach.
6. Implement and test incrementally.

Preserve existing API behavior.

---

## 15. Day 8: Asynchronous Programming in .NET

Status: COMPLETED (learning and async refactoring)

Date: 2026-12-29

### 15.1. Learning Objectives

Day 8 focused on understanding asynchronous programming in
.NET and applying async/await to the existing FootballManagement
application.

Topics studied:

- Synchronous vs Asynchronous Programming
- Task and Task<T>
- async / await
- Thread Pool fundamentals
- Blocking vs Non-blocking operations
- Thread.Sleep() vs Task.Delay()
- I/O-bound operations
- Async scalability
- Sync-over-Async anti-pattern
- Task.FromResult()
- EF Core ToListAsync()
- Async exception propagation
- Async All The Way

### 15.2. Synchronous vs Asynchronous Programming

Synchronous operations may block the executing thread while
waiting for an operation to complete.

For example:

```csharp
Thread.Sleep(3000);
```

This blocks the current thread for approximately three seconds.

Asynchronous operations can suspend execution without
blocking the current thread during an asynchronous wait.

For example:

```csharp
await Task.Delay(3000);
```

Task.Delay() creates a Task representing a delay.

Awaiting that Task suspends the async method until the
delay completes, without blocking a thread during the wait.

Important:

- Async does not automatically make an operation faster.
- Async can improve scalability by reducing blocked threads.
- Async does not necessarily create additional threads.
- Code after await may execute on a different thread.
- Async is especially useful for I/O-bound workloads.

### 15.3. Task and Task<T>

Task represents an asynchronous operation that does not
produce a result.

Task<T> represents an asynchronous operation that produces
a result of type T.

Example:

```csharp
public async Task<int> GetNumberAsync()
{
    await Task.Delay(1000);
    return 100;
}
```

The caller can retrieve the result using:

```csharp
int number = await GetNumberAsync();
```

The async modifier enables the use of await within
the method.

A method returning Task<T> does not necessarily require
the async modifier.

### 15.4. Hands-on 1: Thread.Sleep vs Task.Delay

Two temporary endpoints were implemented:

- GET /api/test-sync
- GET /api/test-async

The synchronous endpoint used:

```csharp
Thread.Sleep(3000);
```

The asynchronous endpoint used:

```csharp
await Task.Delay(3000);
```

Both endpoints recorded:

- Thread ID before the operation
- Thread ID after the operation
- Elapsed execution time

Verified results:

Synchronous:

```json
{
  "mode": "Synchronous",
  "threadBefore": 18,
  "threadAfter": 18,
  "elapsedMs": 3001
}
```

Asynchronous:

```json
{
  "mode": "Asynchronous",
  "threadBefore": 9,
  "threadAfter": 12,
  "elapsedMs": 3001
}
```

Observations:

1. Both operations took approximately three seconds.
2. The synchronous operation executed on the same thread.
3. The async continuation executed on a different thread
   in this experiment.
4. Thread ID changes are not required for asynchronous
   execution.
5. The primary benefit of Task.Delay() is that it does
   not block a thread during the delay.

### 15.5. Hands-on 2: Concurrent HTTP Requests

Ten concurrent HTTP requests were sent to each endpoint.

Actual measured results:

| Endpoint        | Requests | Total Time    |
| --------------- | -------- | ------------- |
| /api/test-sync  | 10       | 4.042 seconds |
| /api/test-async | 10       | 3.028 seconds |

The asynchronous endpoint completed approximately
1.014 seconds sooner in this experiment.

Important conclusions:

- Ten requests requiring three seconds each do not
  necessarily require thirty seconds in total.
- Synchronous requests can execute concurrently when
  sufficient worker threads are available.
- Blocking operations occupy worker threads.
- Asynchronous waits do not require dedicated blocked
  threads.
- Async can improve throughput and scalability.
- A single experiment does not establish a general
  performance improvement percentage.

The experiment used Task.Delay(), not real database I/O.

### 15.6. Sync-over-Async Anti-pattern

The following implementation was discussed:

```csharp
public List<Player> GetPlayers()
{
    return _repository.GetAllAsync().Result;
}
```

This is problematic because accessing Result blocks the
calling thread until the Task completes.

Potential consequences:

- Reduced scalability
- Thread Pool starvation
- Deadlock risks in certain synchronization contexts

The recommended approach is Async All The Way.

Example:

```csharp
public async Task<List<Player>> GetPlayersAsync()
{
    return await _repository.GetAllAsync();
}
```

### 15.7. Source Code Inspection

The user provided the actual contents of:

- IPlayerRepository.cs
- PlayerRepository.cs
- InMemoryPlayerRepository.cs
- IPlayerService.cs
- PlayerService.cs
- Program.cs

The source code was inspected before refactoring.

The original implementation used synchronous methods:

```csharp
List<Player> GetAll();
```

```csharp
List<Player> GetPlayers();
```

The repository queried SQLite using:

```csharp
_context.Players.AsNoTracking().ToList();
```

### 15.8. Async Refactoring

The application was refactored to use asynchronous
methods throughout the Player retrieval flow.

#### IPlayerRepository

Updated contract:

```csharp
Task<List<Player>> GetAllAsync();
```

#### PlayerRepository

Updated implementation:

```csharp
public async Task<List<Player>> GetAllAsync()
{
    return await _context.Players
        .AsNoTracking()
        .ToListAsync();
}
```

AsNoTracking() was preserved.

#### InMemoryPlayerRepository

Updated to satisfy the asynchronous repository interface.

The implementation uses:

```csharp
return Task.FromResult(players);
```

Task.FromResult() returns a successfully completed Task
containing an existing result.

It does not create asynchronous I/O.

The existing sample data was preserved.

#### IPlayerService

Updated contract:

```csharp
Task<List<Player>> GetPlayersAsync();
```

#### PlayerService

Updated implementation:

```csharp
public async Task<List<Player>> GetPlayersAsync()
{
    return await _repository.GetAllAsync();
}
```

#### Minimal API

Updated endpoint:

```csharp
app.MapGet("/api/players", async (IPlayerService playerService) =>
{
    var players = await playerService.GetPlayersAsync();

    return Results.Ok(players);
});
```

The HTTP endpoint URL and successful response contract
were preserved.

### 15.9. Updated Request Flow

```text
HTTP GET /api/players
        |
        v
Minimal API async handler
        |
        v
IPlayerService.GetPlayersAsync()
        |
        v
PlayerService.GetPlayersAsync()
        |
        v
IPlayerRepository.GetAllAsync()
        |
        v
PlayerRepository.GetAllAsync()
        |
        v
EF Core ToListAsync()
        |
        v
SQLite
```

The implementation follows the Async All The Way principle.

Important SQLite limitation:

Although EF Core exposes asynchronous query APIs,
the SQLite provider does not provide true asynchronous
I/O for all underlying operations.

Therefore, switching from ToList() to ToListAsync()
does not guarantee improved database performance
or scalability with SQLite.

### 15.10. Compiler Errors Observed

During incremental refactoring, the user observed
compiler error CS1061.

First occurrence:

```text
'IPlayerRepository' does not contain a definition for 'GetAll'
```

Cause:

PlayerService still referenced the old repository method
after IPlayerRepository was changed.

Second occurrence:

```text
'IPlayerService' does not contain a definition for 'GetPlayers'
```

Cause:

Program.cs still referenced the old service method
after IPlayerService was changed.

These errors demonstrated how interface changes
affect dependent components.

The user subsequently completed the refactoring
and confirmed that the solution built successfully.

### 15.11. Async Exception Propagation

Exceptions from asynchronous database operations
can propagate through awaited Tasks.

Expected propagation path:

```text
PlayerRepository
      |
      v
PlayerService
      |
      v
Minimal API
      |
      v
Global Exception Handler
```

If an exception remains unhandled, the existing
Global Exception Handler can convert it into an
HTTP 500 Problem Details response.

This behavior was studied conceptually during Day 8.

No dedicated asynchronous exception test was reported.

### 15.12. Verified Results

Confirmed by the user:

- Async repository refactoring completed.
- Async service refactoring completed.
- Minimal API endpoint updated.
- Solution build succeeded.
- GET /api/players returned HTTP 200.
- Response data was correct.
- Existing API behavior was preserved.

No database schema changes were required.

No new EF Core migration was required.

### 15.13. Cleanup Status

Two temporary endpoints were used during Day 8:

- GET /api/test-sync
- GET /api/test-async

Their removal was recommended.

At the time of documentation, the user had not explicitly
confirmed their removal or a post-cleanup regression test.

Cleanup verification remains pending.

### 15.14. Security Warnings

During Day 8, dotnet build reported NU1903 warnings
for the following packages:

- Microsoft.OpenApi 2.0.0
- SQLitePCLRaw.lib.e_sqlite3 2.1.11

The warnings indicated known high-severity vulnerabilities.

These warnings were not the cause of the CS1061 errors.

Dependency investigation and remediation remain pending.

Package upgrades should be reviewed separately to avoid
introducing unrelated changes during async refactoring.

### 15.15. Key Learning Outcomes

1. Async does not necessarily reduce individual request latency.
2. Async can improve scalability for asynchronous I/O workloads.
3. Task does not represent a dedicated thread.
4. Await does not necessarily resume on the original thread.
5. Thread.Sleep() blocks the executing thread.
6. Task.Delay() does not block a thread during its delay.
7. Task.FromResult() can return an already-completed Task.
8. Result and Wait() can cause Sync-over-Async problems.
9. Async operations should propagate through dependent layers.
10. EF Core provides asynchronous query APIs.
11. SQLite asynchronous I/O limitations must be considered.
12. Exceptions propagate through awaited Tasks.
13. Interface changes must be coordinated across implementations
    and callers.

### 15.16. Remaining Verification

Before committing Day 8 changes:

- Confirm temporary endpoints have been removed.
- Run dotnet build after cleanup.
- Verify GET /api/players still returns HTTP 200.
- Review git diff.
- Review git status.
- Confirm no local database or secrets are staged.
- Commit and push when ready.

The Git commit and push status have not been verified.

---

## 16. Next Session: Day 9

Proposed topic:

CancellationToken and Request Cancellation

Learning objectives:

1. Understand cancellation in asynchronous programming.
2. Learn how CancellationToken works.
3. Understand cooperative cancellation.
4. Learn how ASP.NET Core handles request cancellation.
5. Understand HttpContext.RequestAborted.
6. Explore cancellation support in EF Core.
7. Discuss how cancellation should propagate through
   API, Application, and Infrastructure layers.

Proposed hands-on:

- Experiment with Task.Delay() and CancellationToken.
- Cancel an asynchronous operation.
- Observe OperationCanceledException.
- Inspect cancellation behavior in Minimal APIs.
- Evaluate adding CancellationToken to existing
  asynchronous service and repository methods.

Important:

Do not automatically change existing interfaces.

Inspect the current implementation and discuss
the impact before refactoring.

## Preserve existing API behavior.

## 17. Day 9: CancellationToken and Request Cancellation

Status: COMPLETED

Completion date: 2026-12-30

### 17.1. Learning Objectives

Day 9 focused on understanding cooperative cancellation
in asynchronous .NET applications and propagating
cancellation signals across the FootballManagement layers.

Topics studied:

- CancellationToken
- CancellationTokenSource
- Cooperative Cancellation
- Cancel()
- CancelAfter()
- IsCancellationRequested
- OperationCanceledException
- TaskCanceledException
- HttpContext.RequestAborted
- Minimal API CancellationToken binding
- CancellationToken propagation
- EF Core cancellation support
- Optional parameters
- Interface contract compatibility

### 17.2. CancellationToken Fundamentals

CancellationToken represents a cancellation signal
that can be passed to an operation.

CancellationTokenSource manages cancellation requests.

Example:

    using var cts = new CancellationTokenSource();

    CancellationToken token = cts.Token;

    cts.Cancel();

After Cancel() is called:

    token.IsCancellationRequested == true

Important:

Cancellation is cooperative.

Calling Cancel() does not forcibly terminate an operation.

The operation must support or explicitly check
the cancellation token.

### 17.3. Cooperative Cancellation Experiment

A temporary endpoint was implemented to compare
Task.Delay() with and without CancellationToken.

Configuration:

    using var cts = new CancellationTokenSource();

    cts.CancelAfter(2000);

    await Task.Delay(10000, cts.Token);

Verified result:

- Cancellation requested after approximately 2 seconds.
- Operation canceled after 2004 milliseconds.
- IsCancellationRequested returned true.

Observed response:

    {
      "message": "Operation was cancelled",
      "elapsedMs": 2004,
      "isCancellationRequested": true
    }

The experiment was repeated without passing the token:

    await Task.Delay(10000);

Verified result:

- Operation completed normally.
- Execution took approximately 10 seconds.
- CancellationTokenSource still requested cancellation.
- Task.Delay did not react because no token was supplied.

Key conclusion:

CancellationTokenSource.Cancel() does not automatically
cancel operations that do not observe its token.

### 17.4. ASP.NET Core Request Cancellation

ASP.NET Core exposes request cancellation through:

    HttpContext.RequestAborted

Minimal APIs can receive the request cancellation token
directly through a CancellationToken parameter.

Example:

    app.MapGet("/api/example",
        async (CancellationToken cancellationToken) =>
    {
        await Task.Delay(10000, cancellationToken);

        return Results.Ok("Completed");
    });

ASP.NET Core binds the CancellationToken parameter
to the current HTTP request cancellation token.

When the client disconnects and the server detects
the disconnection, cancellation can be requested.

However, downstream operations must still cooperate
with cancellation.

### 17.5. Request Cancellation Experiment

A temporary endpoint was implemented:

    GET /api/test-request-cancellation

The endpoint executed:

    await Task.Delay(10000, ct);

The client request was canceled using curl
with a two-second maximum request duration.

Observed server logs:

    Request started
    Request cancelled after 1450 ms
    RequestAborted: True

Verified conclusions:

1. ASP.NET Core detected request cancellation.
2. HttpContext.RequestAborted was signaled.
3. Task.Delay reacted to the cancellation token.
4. The operation ended before the original
   ten-second delay completed.

The measured server-side duration was not exactly
two seconds because client and server measurements
have different starting points.

### 17.6. Source Code Inspection

The user provided the contents of six source files:

- IPlayerRepository.cs
- PlayerRepository.cs
- InMemoryPlayerRepository.cs
- IPlayerService.cs
- PlayerService.cs
- Program.cs

The files were inspected before refactoring.

The implementation initially used asynchronous methods
without CancellationToken parameters.

Repository contract:

    Task<List<Player>> GetAllAsync();

Service contract:

    Task<List<Player>> GetPlayersAsync();

EF Core query:

    _context.Players.AsNoTracking().ToListAsync();

### 17.7. CancellationToken Refactoring

The application was updated to propagate cancellation
through API, Application, and Infrastructure layers.

#### IPlayerRepository

Updated contract:

    Task<List<Player>> GetAllAsync(
        CancellationToken cancellationToken = default);

#### PlayerRepository

Updated implementation:

    public async Task<List<Player>> GetAllAsync(
        CancellationToken cancellationToken = default)
    {
        return await _context.Players
            .AsNoTracking()
            .ToListAsync(cancellationToken);
    }

AsNoTracking() was preserved.

#### InMemoryPlayerRepository

The method signature was updated to implement
the new repository interface.

The existing sample data and Task.FromResult()
implementation were preserved.

Task.FromResult() does not perform asynchronous I/O.

The in-memory implementation does not actively
observe cancellation in its current form.

#### IPlayerService

Updated contract:

    Task<List<Player>> GetPlayersAsync(
        CancellationToken cancellationToken = default);

#### PlayerService

Updated implementation:

    public async Task<List<Player>> GetPlayersAsync(
        CancellationToken cancellationToken = default)
    {
        return await _repository.GetAllAsync(
            cancellationToken);
    }

#### Minimal API

Updated endpoint:

    app.MapGet("/api/players",
        async (
            IPlayerService playerService,
            CancellationToken cancellationToken) =>
    {
        var players = await playerService
            .GetPlayersAsync(cancellationToken);

        return Results.Ok(players);
    });

The endpoint URL and successful response contract
were preserved.

### 17.8. Updated Request Flow

    HTTP GET /api/players
              |
              v
    Minimal API
    CancellationToken
              |
              v
    IPlayerService.GetPlayersAsync(token)
              |
              v
    PlayerService.GetPlayersAsync(token)
              |
              v
    IPlayerRepository.GetAllAsync(token)
              |
              v
    PlayerRepository.GetAllAsync(token)
              |
              v
    EF Core ToListAsync(token)
              |
              v
    SQLite

Important:

CancellationToken must be explicitly propagated
through each application layer.

ASP.NET Core does not automatically inject
the request token into arbitrary service
and repository method calls.

### 17.9. Optional Parameters

The following declaration was introduced:

    CancellationToken cancellationToken = default

This allows callers to omit the argument.

Example:

    await repository.GetAllAsync();

However, omitting the argument means the method
does not receive the original request cancellation signal.

Optional parameters improve compatibility
with existing call sites.

They also introduce the risk of accidentally
forgetting to propagate cancellation.

### 17.10. Interface Compatibility Experiment

During refactoring, the user observed:

    error CS0535

    'InMemoryPlayerRepository' does not implement
    interface member
    'IPlayerRepository.GetAllAsync(CancellationToken)'

Cause:

The interface method signature was updated,
but InMemoryPlayerRepository still implemented
the old parameterless signature.

Important learning:

An optional parameter does not make two
different method signatures equivalent.

All implementations must satisfy the
updated interface contract.

The user correctly predicted this error.

### 17.11. Verified Results

Confirmed by the user:

- Cooperative cancellation experiment completed.
- Cancellation after approximately 2004 ms observed.
- Task.Delay without token completed after approximately 10 seconds.
- RequestAborted cancellation experiment completed.
- Request cancellation observed after 1450 ms.
- RequestAborted.IsCancellationRequested returned true.
- Repository and service cancellation refactoring completed.
- Minimal API updated.
- Solution build succeeded.
- GET /api/players returned HTTP 200.
- Post-cleanup build and API regression checks passed.

The user was instructed to remove temporary endpoints.

Post-cleanup build and API success were confirmed.

The final source code after cleanup was not
independently re-inspected.

No database schema changes were required.

No EF Core migration was required.

### 17.12. Important Limitations

EF Core accepts CancellationToken in asynchronous
query methods such as ToListAsync().

However, actual cancellation depends on
the database provider and underlying operation.

SQLite has limitations regarding asynchronous I/O.

The Day 9 experiments verified cancellation
using Task.Delay(), not a long-running SQLite query.

Therefore:

- Request cancellation behavior was verified.
- CancellationToken propagation was implemented.
- Actual SQLite query cancellation was not verified.
- Database performance improvements were not measured.

### 17.13. Exception Handling Considerations

OperationCanceledException can represent
an expected cancellation rather than
an unexpected application failure.

When the client disconnects, sending an HTTP
response may no longer be possible.

Cancellation-related logging and exception
handling should distinguish expected
request cancellation from genuine server errors.

The existing Global Exception Handler was not
reported as modified during Day 9.

Cancellation-specific production exception
handling remains a future improvement.

### 17.14. Security Warnings

The following NU1903 warnings were observed:

- Microsoft.OpenApi 2.0.0
- SQLitePCLRaw.lib.e_sqlite3 2.1.11

These warnings indicate known high-severity
dependency vulnerabilities.

They did not cause the CS0535 compilation error.

Dependency remediation remains pending.

### 17.15. Key Learning Outcomes

1. CancellationToken carries cancellation signals.
2. CancellationTokenSource requests cancellation.
3. Cancellation is cooperative.
4. Cancel() does not forcibly terminate operations.
5. CancelAfter() schedules a cancellation request.
6. Task.Delay() must receive a token to react.
7. ASP.NET Core exposes HttpContext.RequestAborted.
8. Minimal APIs can automatically bind request tokens.
9. CancellationToken must propagate across layers.
10. EF Core supports cancellation token parameters.
11. Database providers may have cancellation limitations.
12. Optional parameters preserve call-site compatibility.
13. Interface implementations must match updated signatures.
14. Cancellation does not automatically imply HTTP 500.
15. Async and cancellation solve different problems.

### 17.16. Remaining Verification

- Review final Git diff and staged changes.
- Confirm temporary endpoints are absent from final source.
- Confirm local database and secrets are not staged.
- Confirm Git commit and push status.
- Investigate NU1903 dependency vulnerabilities.
- Review cancellation-specific exception logging.

---

## 18. Next Session: Day 10

Proposed topic:

Logging and Observability Fundamentals

### 18.1. Learning Objectives

1. Understand why production applications need logging.
2. Learn ASP.NET Core ILogger<T>.
3. Understand structured logging.
4. Learn logging levels:
   - Trace
   - Debug
   - Information
   - Warning
   - Error
   - Critical
5. Understand logging scopes.
6. Understand correlation IDs and TraceIdentifier.
7. Distinguish logs, metrics, and traces.
8. Understand logging during exception handling.
9. Learn how to avoid logging sensitive information.

### 18.2. Proposed Hands-on

- Inspect existing ASP.NET Core logging configuration.
- Introduce ILogger<T> through Dependency Injection.
- Add structured logs to the Player retrieval flow.
- Observe logs during successful API requests.
- Examine logging behavior during exceptions.
- Discuss cancellation-aware logging.
- Explore HTTP request correlation.
- Review logging overhead and sensitive data risks.

### 18.3. Architectural Considerations

Logging is a cross-cutting concern.

Potential affected components:

- FootballManagement.API
- FootballManagement.Application
- FootballManagement.Infrastructure

Avoid adding unnecessary logging dependencies
to the Domain layer.

Do not automatically introduce third-party
logging frameworks.

Start with the built-in ASP.NET Core
logging abstractions.

### 18.4. Important Rules

Before implementing Day 10:

1. Inspect current source code.
2. Inspect appsettings logging configuration.
3. Review existing Global Exception Handler.
4. Explain proposed changes.
5. Discuss significant architectural changes.
6. Implement incrementally.
7. Verify logs using actual runtime output.
8. Preserve existing HTTP response behavior.

Do not claim logging behavior is verified
until runtime evidence is available.

---

---

## 19. Day 10: Logging & Observability Fundamentals

Status: COMPLETED (Core Logging Fundamentals)

Completion date: 2026-12-31

### 19.1. Learning Objectives

Day 10 focused on introducing application logging
to FootballManagement using built-in .NET logging
abstractions.

Topics studied:

- Logging fundamentals
- ILogger<T>
- Dependency Injection for logging
- Logging categories
- Logging levels
- Structured Logging
- Logging configuration
- Exception Logging
- Global Exception Handler logging behavior
- Logging Scope fundamentals
- Correlation ID fundamentals
- HttpContext.TraceIdentifier
- MSBuild troubleshooting

The core logging objectives were completed.

Logging Scope and Correlation ID implementation
remain partially verified.

### 19.2. ILogger<T>

ASP.NET Core provides built-in logging services.

WebApplication.CreateBuilder(args) configures
logging services by default.

Example:

    ILogger<PlayerService>

The generic parameter T identifies the logging
category, normally using the fully qualified
name of the class.

Example category:

    FootballManagement.Application.Services.PlayerService

ILogger<T> can be injected through constructor
injection.

The user learned that:

1. Dependency Injection registration determines
   whether a service can be resolved at runtime.

2. Package and assembly references determine
   whether types are available at compile time.

3. Using directives allow referencing types
   without fully qualified names.

These concepts are related but distinct.

### 19.3. Logging Package

PlayerService belongs to:

    FootballManagement.Application

The Application project initially could not
resolve ILogger<T>.

Observed compiler issue:

    The type or namespace name 'Extensions'
    does not exist in the namespace 'Microsoft'

The user installed:

    Microsoft.Extensions.Logging.Abstractions

The user confirmed the issue was resolved.

This package provides logging abstractions
without requiring a specific logging provider
inside the Application layer.

### 19.4. PlayerService Logging

ILogger<PlayerService> was introduced into
PlayerService through constructor injection.

Implementation pattern:

```csharp
private readonly ILogger<PlayerService> _logger;

public PlayerService(
    IPlayerRepository repository,
    ILogger<PlayerService> logger)
{
    _repository = repository;
    _logger = logger;
}
```

Structured logs were added around the existing
asynchronous repository operation.

Implementation pattern:

```csharp
public async Task<List<Player>> GetPlayersAsync(
    CancellationToken cancellationToken = default)
{
    _logger.LogInformation(
        "Starting to retrieve players");

    var players = await _repository.GetAllAsync(
        cancellationToken);

    _logger.LogInformation(
        "Successfully retrieved {PlayerCount} players",
        players.Count);

    return players;
}
```

The existing asynchronous flow and
CancellationToken propagation were preserved.

The final source code after cleanup was not
independently re-inspected.

### 19.5. Logging Levels

The following levels were studied:

| Level       | Purpose                              |
| ----------- | ------------------------------------ |
| Trace       | Very detailed diagnostic information |
| Debug       | Debugging information                |
| Information | Normal application operations        |
| Warning     | Unexpected but non-fatal situations  |
| Error       | Failed operations                    |
| Critical    | Severe failures                      |

The user correctly understood that expected
request cancellation should not automatically
be logged as an Error.

### 19.6. Structured Logging

The difference between string interpolation
and structured logging was studied.

String interpolation:

```csharp
_logger.LogInformation(
    $"Retrieved {count} players");
```

Structured logging:

```csharp
_logger.LogInformation(
    "Retrieved {PlayerCount} players",
    count);
```

Structured logging preserves named properties
when supported by the logging provider.

This improves log querying, filtering,
and analysis.

### 19.7. Verified Runtime Logging

The user provided actual console output:

    info: FootballManagement.Application.Services.PlayerService[0]
          Starting to retrieve players

    info: Microsoft.EntityFrameworkCore.Database.Command[20101]
          Executed DbCommand (4ms)

    SELECT "p"."Id", "p"."Name", "p"."Position"
    FROM "Players" AS "p"

    info: FootballManagement.Application.Services.PlayerService[0]
          Successfully retrieved 1 players

Verified conclusions:

- ILogger<PlayerService> was operational.
- Application logs appeared in console output.
- EF Core command logging was operational.
- SQLite returned one player.
- Structured logging was implemented.
- The existing Player retrieval flow executed successfully.

### 19.8. Exception Logging Experiment

A temporary endpoint was introduced:

    GET /api/test-error

The endpoint deliberately threw:

```csharp
throw new InvalidOperationException(
    "Simulated database failure");
```

The existing Global Exception Handler returned:

    HTTP 500 Internal Server Error

Response:

```json
{
  "type": "https://tools.ietf.org/html/rfc9110#section-15.6.1",
  "title": "Internal Server Error",
  "status": 500,
  "detail": "An unexpected error occurred"
}
```

The console automatically recorded:

    fail: Microsoft.AspNetCore.Diagnostics.ExceptionHandlerMiddleware[1]

    An unhandled exception has occurred
    while executing the request.

    System.InvalidOperationException:
    Simulated database failure

Verified conclusions:

1. ExceptionHandlerMiddleware logged the exception.
2. Exception type and stack trace were available.
3. The HTTP response did not expose internal details.
4. Explicit LogError() in PlayerService was unnecessary
   for this particular unhandled exception.
5. Logging the same exception at multiple layers
   can produce duplicate error logs.

### 19.9. Logging Scope and Correlation ID

The following concepts were introduced:

- ILogger.BeginScope()
- HttpContext.TraceIdentifier
- Request correlation
- Logging context propagation
- Console Logger scope configuration

A logging middleware was introduced
to associate RequestId with HTTP requests.

Implementation pattern:

```csharp
app.Use(async (context, next) =>
{
    var logger = context.RequestServices
        .GetRequiredService<ILogger<Program>>();

    using (logger.BeginScope(
        new Dictionary<string, object>
        {
            ["RequestId"] = context.TraceIdentifier
        }))
    {
        await next(context);
    }
});
```

The user correctly identified that separate
HTTP requests normally have separate
TraceIdentifier values.

However, RequestId did not appear in
the observed console logs.

Several configuration changes were attempted,
but successful scope output was not verified.

Status:

    NOT COMPLETED

The logging scope experiment was stopped
to avoid exceeding the learning time budget.

Logging Scope and Correlation ID may be
revisited in a future lesson.

### 19.10. MSBuild Troubleshooting

During Day 10, the API project encountered
build errors unrelated to application logging.

Environment:

- macOS 15.4
- Apple Silicon ARM64
- .NET SDK 10.0.405
- MSBuild 18.9.25
- SDK managed through dotnetup

First observed error:

    MSB3021

The build output contained recursively nested
directories such as:

    bin/Debug/net10.0/bin/Debug/net10.0/...

After cleaning build artifacts, another error
was observed:

    MSB3552

    Resource file "**/*.resx" cannot be found.

The API project file was inspected.

No custom wildcard configuration was found.

MSBuild evaluation returned:

    EmbeddedResource: []

The Content item list contained:

- appsettings.json
- appsettings.Development.json

No Directory.Build.props or
Directory.Build.targets files were found
inside the repository.

### 19.11. Temporary MSBuild Workaround

The following command was tested:

```bash
dotnet build \
    FootballManagement.API/FootballManagement.API.csproj \
    -p:EnableDefaultEmbeddedResourceItems=false
```

Verified result:

    Build succeeded with 6 warnings.

The workaround disables automatic discovery
of embedded resource files.

The following property was recommended
for FootballManagement.API.csproj:

```xml
<EnableDefaultEmbeddedResourceItems>false</EnableDefaultEmbeddedResourceItems>
```

The root cause of MSB3552 remains unconfirmed.

The workaround should be reviewed if the
project introduces .resx resources.

A normal build after the permanent project-file
change was not independently confirmed.

### 19.12. Security Warnings

The following NU1903 warnings remain:

- Microsoft.OpenApi 2.0.0
- SQLitePCLRaw.lib.e_sqlite3 2.1.11

These warnings indicate known high-severity
dependency vulnerabilities.

Dependency remediation remains pending.

### 19.13. Cleanup

The user confirmed cleanup was completed.

Temporary experimental code was intended
to be removed after testing.

The exact final source files were not
independently inspected after cleanup.

Git commit and push status have not been
confirmed for Day 10.

### 19.14. Key Learning Outcomes

1. ILogger<T> provides typed logging abstractions.
2. Logging services are configured by default
   in ASP.NET Core applications.
3. Class library projects may require additional
   logging abstraction references.
4. Structured logging uses named properties.
5. Information logs describe normal operations.
6. Error logs describe failures.
7. ExceptionHandlerMiddleware can automatically
   record unhandled exceptions.
8. Duplicate exception logging should be avoided.
9. Logging and Exception Handling serve
   different purposes.
10. Logging Scope can provide contextual
    information across asynchronous operations.
11. HttpContext.TraceIdentifier identifies
    individual HTTP requests.
12. Logging Scope output remains unverified.
13. MSBuild configuration issues can occur
    independently of C# compilation errors.
14. Build workarounds should not be confused
    with confirmed root-cause fixes.

---

## 20. Day 11: REST API Design and Resource Modeling

**Status: COMPLETED**

**Completion date: 2027-01-01**

### 20.1. Learning Objectives

Day 11 focused on REST API design and resource-oriented endpoint implementation in FootballManagement.

Topics studied:

- REST resource-oriented design
- Collection vs single-resource endpoints
- HTTP methods:
  - GET
  - POST
  - PUT
  - PATCH
  - DELETE
- Route parameters
- Route constraints
- Resource identifiers
- HTTP status codes
- API contracts
- Repository and Service responsibilities
- HTTP response handling in Minimal APIs

### 20.2. REST Resource Modeling

The following endpoint conventions were studied:

Collection resource:

    GET /api/players

Single resource:

    GET /api/players/{id}

Examples:

    GET /api/players/1
    GET /api/players/2

REST endpoints should describe resources rather than actions.

Prefer:

    /api/players/1

Instead of action-oriented routes such as:

    /api/getPlayerById/1

The distinction between collection and single-resource responses was reinforced:

- An existing collection can return HTTP 200 with an empty array.
- A single resource that does not exist normally returns HTTP 404.

### 20.3. HTTP Methods

The following HTTP methods were reviewed:

| Method | Purpose                     |
| ------ | --------------------------- |
| GET    | Retrieve a resource         |
| POST   | Create a resource           |
| PUT    | Replace an entire resource  |
| PATCH  | Partially update a resource |
| DELETE | Delete a resource           |

PUT vs PATCH:

- PUT represents replacement of the resource.
- PATCH represents a partial modification.

These methods were studied conceptually. Only GET was implemented during Day 11.

### 20.4. Repository Contract Changes

Before implementation, the user provided and inspected the current source code.

The following contract was added to IPlayerRepository:

```csharp
Task<Player?> GetByIdAsync(
    int id,
    CancellationToken cancellationToken = default);
```

Important design decisions:

- The repository receives a resource identifier.
- The return type is nullable because the resource may not exist.
- CancellationToken is propagated to support cooperative cancellation.
- The repository does not depend on HTTP status codes.

### 20.5. PlayerRepository Implementation

The EF Core repository implementation:

```csharp
public async Task<Player?> GetByIdAsync(
    int id,
    CancellationToken cancellationToken = default)
{
    return await _context.Players
        .AsNoTracking()
        .FirstOrDefaultAsync(
            p => p.Id == id,
            cancellationToken);
}
```

Important details:

- AsNoTracking() is preserved for read-only queries.
- FirstOrDefaultAsync() retrieves the matching Player or null.
- CancellationToken is passed to the EF Core query.
- Id is the Player primary key.

### 20.6. InMemoryPlayerRepository Implementation

The user updated the sample data to use unique identifiers:

| Id  | Name    | Position    |
| --- | ------- | ----------- |
| 1   | Messi   | Forward     |
| 2   | Vuong   | Middlefield |
| 3   | Ronaldo | Forward     |

The GetByIdAsync implementation uses:

```csharp
var targetPlayer = players.FirstOrDefault(
    p => p.Id == id);

return targetPlayer;
```

The implementation returns null when no matching Player exists.

Important follow-up:

- The current implementation recreates the sample list in both GetAllAsync() and GetByIdAsync().
- GetByIdAsync() is declared async but does not contain await.
- Consider extracting a shared sample-data factory.
- Consider returning Task.FromResult() and checking cancellation explicitly for this synchronous in-memory operation.

These cleanup improvements were discussed but were not confirmed as implemented.

The active application uses PlayerRepository, not InMemoryPlayerRepository.

### 20.7. Service Contract Changes

The following method was added to IPlayerService:

```csharp
Task<Player?> GetPlayerByIdAsync(
    int id,
    CancellationToken cancellationToken = default);
```

PlayerService delegates the operation to the repository:

```csharp
var player = await _repository.GetByIdAsync(
    id,
    cancellationToken);
```

When no Player is found:

```csharp
if (player == null)
{
    _logger.LogWarning(
        "Player with ID {PlayerId} was not found",
        id);

    return null;
}
```

Logging was added for:

- Starting a Player lookup.
- Player not found.
- Successful Player retrieval.

Architectural decision:

The Service layer returns Player or null.

It does not return HTTP 404 or depend on ASP.NET Core response types.

The API layer is responsible for translating the application result into an HTTP response.

### 20.8. API Endpoint Implementation

The following endpoint was introduced in Program.cs:

```csharp
app.MapGet("/api/players/{id:int}", async (
    int id,
    IPlayerService playerService,
    CancellationToken cancellationToken) =>
{
    var player = await playerService.GetPlayerByIdAsync(
        id,
        cancellationToken);

    if (player is null)
    {
        return Results.NotFound();
    }

    return Results.Ok(player);
});
```

The existing endpoint was preserved:

```csharp
GET /api/players
```

New endpoint:

```http
GET /api/players/{id:int}
```

The route parameter is bound to an integer.

The :int route constraint restricts route matching to values that can be parsed as integers.

It does not check whether a Player exists in the database.

### 20.9. Route Constraint and Model Binding

The following routes were compared:

```csharp
"/api/players/{id}"
"/api/players/{id:int}"
```

With the :int constraint:

- `/api/players/1` matches.
- `/api/players/999999` matches.
- `/api/players/abc` does not match this endpoint.

Without the :int constraint, the route can match the string `abc`, but ASP.NET Core cannot bind that value to a non-nullable int parameter.

For the Minimal API endpoint discussed:

- Route constraint mismatch normally results in HTTP 404.
- Failed binding of a non-nullable integer parameter normally results in HTTP 400.

The user initially selected HTTP 404 as the database response for invalid string input, then reviewed the distinction between routing, model binding, and database execution.

Important conclusion:

Invalid route input should not be confused with a database lookup that returns no resource.

### 20.10. Verified Build and Runtime Results

The user confirmed:

    dotnet build

Result:

    OK / Build succeeded

The application was launched and tested using:

    http://localhost:5248

Actual HTTP results:

| Request                 | Actual status | Result |
| ----------------------- | ------------: | ------ |
| GET /api/players        |           200 | Pass   |
| GET /api/players/1      |           200 | Pass   |
| GET /api/players/999999 |           404 | Pass   |
| GET /api/players/abc    |           404 | Pass   |

Actual collection response:

```json
[
  {
    "id": 1,
    "name": "Messi",
    "position": "Forward"
  }
]
```

Actual single-resource response:

```json
{
  "id": 1,
  "name": "Messi",
  "position": "Forward"
}
```

The database returned one Player during this test.

Verified conclusions:

1. The existing collection endpoint continued working.
2. The new single-resource endpoint returned the expected Player.
3. A non-existent Player ID returned HTTP 404.
4. An invalid string route parameter did not reach the Player lookup endpoint.
5. The new endpoint was successfully compiled and executed.
6. The existing API behavior was preserved.

### 20.11. Current API Request Flow

```text
HTTP GET /api/players/1
          |
          v
ASP.NET Core Minimal API
          |
          v
IPlayerService.GetPlayerByIdAsync()
          |
          v
PlayerService
          |
          v
IPlayerRepository.GetByIdAsync()
          |
          v
PlayerRepository
          |
          v
FootballDbContext
          |
          v
SQLite
```

Response mapping:

```text
Player found
    -> HTTP 200 OK

Player not found
    -> HTTP 404 Not Found
```

### 20.12. Architecture Principles Reinforced

Day 11 reinforced the following responsibilities:

**Domain**

- Contains Player entity.
- Does not depend on HTTP or database implementation.

**Application**

- Defines repository and service contracts.
- Implements application-level lookup behavior.
- Returns Player or null.

**Infrastructure**

- Implements EF Core data access.
- Uses AsNoTracking() for read-only queries.

**API**

- Defines resource-oriented HTTP routes.
- Binds route parameters.
- Converts application results into HTTP responses.

### 20.13. Key Learning Outcomes

1. REST endpoints should model resources rather than actions.
2. Collection and single-resource endpoints have different semantics.
3. GET is used to retrieve resources.
4. PUT and PATCH represent different update semantics.
5. Route parameters identify individual resources.
6. Route constraints control route matching.
7. Route constraints are different from business validation.
8. Model binding occurs before endpoint logic executes.
9. Repository should not depend on HTTP status codes.
10. Service should not depend on ASP.NET Core HTTP response types.
11. Nullable return types can represent missing resources.
12. API layer maps missing resources to HTTP 404.
13. HTTP 200 with an empty collection is different from HTTP 404.
14. CancellationToken should continue propagating across layers.
15. Integration testing should verify both new and existing endpoints.

### 20.14. Remaining Verification and Technical Debt

The following items remain unresolved or unverified:

**Day 11 cleanup:**

- Extract shared sample data in InMemoryPlayerRepository.
- Remove unnecessary async modifier from its synchronous lookup implementation.
- Remove unused `using System.Security` from IPlayerService.cs.
- Consider readonly fields for PlayerService dependencies.
- Review consistency of structured logging placeholder names.
- Review final git diff and git status.
- Confirm Git commit and push status.

**Previously identified technical debt:**

- Logging Scope and Correlation ID output verification.
- MSBuild root-cause investigation.
- NU1903 dependency vulnerability remediation:
  - Microsoft.OpenApi 2.0.0
  - SQLitePCLRaw.lib.e_sqlite3 2.1.11
- Cancellation-aware exception handling.
- Review current .csproj configuration and build workaround.
- Confirm no temporary experimental endpoints remain.

No database schema changes or EF Core migrations were required for Day 11.

Git commit and push status have not been confirmed.

---

## 21. Next Session: Day 12

Status: NOT STARTED

The next topic should be selected after reviewing the 90-day roadmap and current project state.

Suggested preparation:

1. Read this PROJECT_CONTEXT.md.
2. Inspect the current source code before proposing changes.
3. Verify the latest Git status.
4. Review unresolved technical debt.
5. Keep the next lesson within approximately 45 minutes.
6. Focus on one primary concept and one hands-on exercise.

Do not assume Day 11 cleanup items have already been implemented.

When continuing, preserve the existing working endpoints:

- GET /api/players
- GET /api/players/{id:int}

Verify actual source code before making further architectural changes.

### Day 12 – POST /api/players – Create Player

**Status:** Completed

**Implemented:**

- Added `CreatePlayerRequest` DTO in API layer, containing `Name` and `Position`, without exposing the database-generated `Id`.
- Added `AddAsync()` to `IPlayerRepository` and `PlayerRepository`.
- Repository persists the entity using `SaveChangesAsync(cancellationToken)` and returns the created Player.
- Added `CreatePlayerAsync()` to `IPlayerService` and implemented it in `PlayerService`.
- Application Service is responsible for creating the Domain Entity.
- Added `POST /api/players` endpoint.
- Added basic input validation for required `Name` and `Position`.
- Returns `201 Created`, the created Player in the response body, and a `Location` header pointing to `/api/players/{id}`.

**Verified:**

- `dotnet build` succeeded.
- POST `/api/players` returned `201 Created`.
- Response contained the generated ID, Name, and Position.
- GET `/api/players/2` returned `200 OK` with the same persisted Player.

**Key architectural decisions:**

- API DTO belongs to the API layer; Application does not depend on API contracts.
- Application Service creates the Domain Entity.
- Repository handles persistence.
- Repository `AddAsync()` must call `SaveChangesAsync()` to persist changes to the database.

**Next:** Continue with Day 13 according to the backend learning roadmap.
