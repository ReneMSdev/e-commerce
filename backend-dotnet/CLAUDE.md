# .NET backend

ASP.NET Core Web API on .NET 10 (LTS), EF Core 10 with Npgsql, PostgreSQL 17.
Implements `api-spec/openapi.yaml`. Layering: controllers → services → EF Core
(`AppDbContext`). Warnings are errors (`Directory.Build.props`).

## Commands (run in `backend-dotnet/` unless noted)

| Purpose | Command |
|---|---|
| Start Docker (cloud sessions only; on a Mac, Docker Desktop/OrbStack) | `sudo dockerd > /tmp/dockerd.log 2>&1 &` |
| Database for local dev | `docker compose up -d db` (repo root) |
| Run the API | `dotnet run --project src/QuickCart.Api` → http://localhost:5000 |
| Build | `dotnet build` |
| Test | `dotnet test` (needs Docker: tests start their own Postgres via Testcontainers; Docker Desktop and OrbStack work as is, Colima needs `DOCKER_HOST` and `TESTCONTAINERS_DOCKER_SOCKET_OVERRIDE` set) |
| Add a migration | `dotnet tool restore && dotnet ef migrations add <Name> --project src/QuickCart.Api --output-dir Data/Migrations` |
| Whole stack in containers | `docker compose up -d --build` (repo root) → API on http://localhost:5000 |

## Structure (`src/QuickCart.Api/`)

- `Controllers/`: HTTP only (routing, status codes, validation messages); one per spec tag
- `Services/`: business logic, behind interfaces registered in `Program.cs`
- `Data/`: `AppDbContext`, `SeedData` (starter catalog, applied by the InitialCreate migration), `Migrations/` (generated)
- `Domain/`: entities and enums; `Contracts/`: request/response records matching spec schemas

## Conventions

- Responses match the spec's schemas exactly (camelCase, enums as names, money as `decimal` with `numeric(10,2)` columns). Errors are problem details: use `NotFound()`, `ValidationProblem(...)`, never ad-hoc error JSON.
- Path IDs bind as `Guid` without a route constraint, so malformed IDs are 400 (spec rule), not 404.
- Tables and columns are snake_case (EFCore.NamingConventions). Plain Postgres features only.
- Config: `ConnectionStrings:Default`, `Cors:AllowedOrigins`, `Database:MigrateOnStartup` (true in Development and Compose; deployed environments migrate separately). The dev database password in `appsettings.Development.json` and `docker-compose.yml` is for the local container only.
- Tests are integration tests through `WebApplicationFactory` against real Postgres; add one per spec behavior.
