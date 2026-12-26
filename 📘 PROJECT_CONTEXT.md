# FootballManagement - Project Context

> Source of truth for the 90-day learning project.
>
> Last updated: 2026-12-27 (Day 6 completed).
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

## 14. Next Session: Day 7

Proposed topic:

Dependency Injection Lifetimes

Main concepts:

- Transient
- Scoped
- Singleton
- Service lifetime boundaries
- DbContext lifetime
- Captive Dependency
- Lifetime-related runtime errors

Learning objective:

Understand why
