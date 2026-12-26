# FootballManagement - Project Context

> Source of truth for the 90-day learning project. Directory tree and source excerpts last verified: 2026-12-25; Day 5 behavior confirmed by user: 2026-12-26. When this document conflicts with current code, current code wins.

## 1. Overview
- Project: FootballManagement, a hands-on Football Management System for a 90-day .NET, System Design and AWS learning challenge.
- Learning cadence: 45 minutes/day; challenge began 2026-12-22.
- Solution: `FootballManagement.slnx`; observed build target `net10.0`.
- Architecture: layered Clean Architecture-inspired separation into API, Application, Domain, Infrastructure.
- Persistence: EF Core with SQLite; database file observed at repository-root `Data/football.db`.
- GitHub: https://github.com/VuongNguyen2393/FootballManagement (remote contents not independently verified).

## 2. Verified directory structure
```text
FootballManagement/
├── Data/
│   └── football.db
├── FootballManagement.API/
│   ├── Program.cs
│   ├── appsettings.json
│   ├── appsettings.Development.json
│   └── FootballManagement.API.csproj
├── FootballManagement.Application/
│   ├── Repositories/IPlayerRepository.cs
│   ├── Services/IPlayerService.cs
│   ├── Services/PlayerService.cs
│   ├── Class1.cs
│   └── FootballManagement.Application.csproj
├── FootballManagement.Domain/
│   ├── Entities/Player.cs
│   ├── Class1.cs
│   └── FootballManagement.Domain.csproj
├── FootballManagement.Infrastructure/
│   ├── Persistence/FootballDbContext.cs
│   ├── Repositories/PlayerRepository.cs
│   ├── Repositories/InMemoryPlayerRepository.cs
│   ├── Migrations/20261225141812_InitialCreate.cs
│   ├── Migrations/20261225141812_InitialCreate.Designer.cs
│   ├── Migrations/FootballDbContextModelSnapshot.cs
│   ├── Class1.cs
│   └── FootballManagement.Infrastructure.csproj
├── .gitignore
├── FootballManagement.slnx
├── PROJECT_CONTEXT.md
└── LessonAndLearn.md  (new Day 5 learning log; add to repository)
```
Generated build output omitted. The tree showed unusual `bin\\Debug` directories; inspect only if troubleshooting build artifacts.

## 3. Verified contracts and implementation

### Domain
`FootballManagement.Domain.Entities.Player` has:
- `int Id { get; set; }`
- `string Name { get; set; } = string.Empty;`
- `string Position { get; set; } = string.Empty;`

### Application
- `IPlayerRepository.GetAll()` returns **`List<Player>`**, synchronously.
- `IPlayerService.GetPlayers()` returns **`List<Player>`**, synchronously.
- `PlayerService(IPlayerRepository repository)` delegates `GetPlayers()` to `_repository.GetAll()`.

### Infrastructure
- `FootballDbContext : DbContext` takes `DbContextOptions<FootballDbContext>` and exposes `DbSet<Player> Players`.
- `PlayerRepository(FootballDbContext context) : IPlayerRepository`; `GetAll()` returns `_context.Players.ToList()`.
- `InMemoryPlayerRepository : IPlayerRepository` returns hard-coded players and remains in source but is **not active in DI**. Its sample data contains duplicate `Id = 2`.
- EF migration files: `20261225141812_InitialCreate` and snapshot; user confirmed migration/database update and successful API call on Day 4.

### API (`Program.cs`)
```csharp
builder.Services.AddDbContext<FootballDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));
builder.Services.AddScoped<IPlayerService, PlayerService>();
builder.Services.AddScoped<IPlayerRepository, PlayerRepository>();

app.UseHttpsRedirection();
app.MapGet("/api/players", (IPlayerService playerservice) =>
    Results.Ok(playerservice.GetPlayers()));
```
- Effective route: `GET /api/players` -> `PlayerService.GetPlayers()` -> `PlayerRepository.GetAll()` -> EF Core -> SQLite.
- `app.MapOpenApi()` is called in Development, but `builder.Services.AddOpenApi()` is commented out in the supplied `Program.cs`; verify behavior before relying on OpenAPI.
- Exact `DefaultConnection` value and path resolution have **not** been inspected. Do not assume the connection string points to `Data/football.db` solely from the tree; user reports API works and the file exists.

## 4. Decisions to preserve
1. Keep repository interfaces in Application and implementations in Infrastructure.
2. Keep domain entity `Player` in Domain.
3. Use EF Core `PlayerRepository` for the running API, not the in-memory implementation.
4. Preserve existing synchronous `List<Player>` signatures until an explicit, coordinated refactor is agreed.
5. Preserve root `Data/football.db` location unless the user decides to move it. The root location supersedes an earlier assumption that it was under Infrastructure.
6. Use the actual `.slnx` filename, not `.sln`.
7. Existing code first, new implementation second: inspect relevant current files before proposing changes; explain contract, DI, migration and API impacts.

## 5. Progress and open verification
- Days 1-3: user studied API basics, DI, Clean Architecture, Repository Pattern and dependency inversion; exact day-by-day mapping is not independently verified here.
- Day 4: EF Core, SQLite, migration `InitialCreate`, database update and successful API call confirmed by user.
- Day 5 (2026-12-26, user-confirmed): studied `IQueryable` vs `IEnumerable`, deferred execution, SQL translation, `ToQueryString()`, Change Tracking, `AsNoTracking()`, scoped DbContext lifetime and identity resolution.
- Day 5 SQL observed from a temporary filtered query: `SELECT "p"."Id", "p"."Name", "p"."Position" FROM "Players" AS "p" WHERE "p"."Position" = 'Forward'`.
- Day 5 tracking experiment: with `AsNoTracking()`, tracked entries = 0; without it, tracked entries = 1 (Players table had one row).
- Day 5 confirmed final change: `PlayerRepository.GetAll()` now returns `_context.Players.AsNoTracking().ToList()`; user confirmed `GET /api/players` still returns correct data. No interface, DI, architecture or schema changes reported.
- Day 5 Git commit/push not yet confirmed. The full current repository source and Git status were not reverified.
- Verify later: actual `.csproj` references/package versions, full appsettings (redact secrets), `.gitignore`, exact connection string, API launch environment, database schema/data, and current Git commit.
- `Class1.cs` files appear in three projects; confirm unused before deleting.
- Do not infer unshown controllers, DTOs, CRUD endpoints, tests, async methods or additional entities.

## 6. Workflow for each new day
**Start:** Attach or paste this file and current relevant code/diff. Ask Copilot to summarize existing signatures and dependencies before proposing changes.

**During:** Learn concept -> short quiz -> implement a small change -> run/test -> explain why. Prefer minimal changes that preserve working behavior.

**Finish:** Record only verified changes, commands/tests that actually passed, newly agreed architectural decisions, unresolved issues and next-day goal. Commit updated context with source code.

**Safety:** Never commit passwords, tokens, local secrets or sensitive data. Review staged files before `git push`. Do not claim a change was implemented until user confirms or code/tests verify it.

## 7. Next session
Day 6 proposed topic (not yet started): ASP.NET Core HTTP status codes and error handling. Before editing code, inspect current files and preserve existing synchronous interfaces and architecture.
