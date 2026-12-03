# .NET backend

ASP.NET Core Web API on .NET 10 (LTS), EF Core 10 with Npgsql, PostgreSQL 17.
`global.json` pins SDK 10.0.404 (newer 10.0.4xx patches allowed); CI reads the same
file, and the Docker images use the `10.0` tags. Don't build or test with a newer SDK.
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
| Whole stack in containers | `docker compose up -d --build` (repo root) → API on http://localhost:5000 (Development environment with dev sign-in; ports bound to localhost only) |

## Structure (`src/QuickCart.Api/`)

- `Controllers/`: HTTP only (routing, status codes, validation messages); one per spec tag
- `Services/`: business logic, behind interfaces registered in `Program.cs`
- `Data/`: `AppDbContext`, `SeedData` (starter catalog, applied by the InitialCreate migration), `Migrations/` (generated); `DesignTimeDbContextFactory` builds the context for `dotnet ef` and migration bundles without running `Program.cs` (keep its options in step with `Program.cs`)
- `Domain/`: entities and enums; `Contracts/`: request/response records matching spec schemas
- `Auth/`: bearer-token setup (`AuthSetup`), settings, claim names, the `Seller` policy, and `DevTokenIssuer`

## Conventions

- Responses match the spec's schemas exactly (camelCase, enums as names, money as `decimal` with `numeric(10,2)` columns). Errors are problem details: use `NotFound()`, `ValidationProblem(...)`, never ad-hoc error JSON.
- Path IDs bind as `Guid` without a route constraint, so malformed IDs are 400 (spec rule), not 404.
- Request DTOs use data annotations (`[Required]`, `[Range]`, `[StringLength]`) with nullable properties, so missing fields are 400s rather than default values. JSON numbers are strict.
- Money: compute order totals only with `Domain/OrderTotals.Calculate` (the spec's rule); prices always come from the database, never the request.
- Anything that reads or changes a user's cart and must stay consistent with checkout runs in a transaction and takes `UserLock.AcquireAsync` first.
- Request text fields get `[NoControlCharacters]` (NUL can't be stored in Postgres; token claims aren't validated this way). New timestamps come from `clock.GetUtcNowForDatabase()` so responses match what's stored.
- Validation error keys are camelCase JSON names (`SystemTextJsonValidationMetadataProvider`); JSON-parse errors are still keyed like `$.quantity`.
- Tables and columns are snake_case (EFCore.NamingConventions). Plain Postgres features only.
- Config: `ConnectionStrings:Default`, `Cors:AllowedOrigins` (http://localhost:3000 in Development settings only; deployed environments set it), `Database:MigrateOnStartup` (true in Development and Compose; deployed environments migrate separately). The dev database password in `appsettings.Development.json` and `docker-compose.yml` is for the local container only.
- Auth: `Auth:Authority` (Clerk issuer) validates Clerk session tokens; without it, `Auth:DevSigningKey` validates locally signed tokens (Development and Testing only; startup fails otherwise) and `POST /api/dev/token` (Development only, not in the spec) issues them for a demo customer or seller. Protected endpoints use `[Authorize]`; seller endpoints use `[Authorize(Policy = Policies.Seller)]`. The role comes from the token's `role` claim and isn't stored. Clerk steps: `docs/clerk-setup.md`.
- Users are created on first authenticated request (`IUserService.GetOrCreateAsync`), keyed by the token's `sub`.
- Uploads: `Cloudinary:CloudName/ApiKey/ApiSecret` (steps: `docs/cloudinary-setup.md`). Product image URLs are checked only by `ImageUrlPolicy` (canonical https, ≤ 2000 characters, hosts in `Products:AllowedImageHosts`, and on `res.cloudinary.com` only the store's own `/<cloud>/image/upload/` path).
- Deployed to Azure Container Apps by `.github/workflows/deploy.yml`, which also runs migrations (settings: `docs/azure-deploy.md`).
- `Data/SeedData.cs` is frozen (it's migration history); don't edit it.
- Tests that create products go in the `SellerApi` collection (own database); the shared `SharedApi` database must keep exactly the 10 seeded products.
- Tests are integration tests through `WebApplicationFactory` against real Postgres; add one per spec behavior. `ApiFactory.Tokens` issues test tokens; use a fresh `sub` per test so tests don't share users.
