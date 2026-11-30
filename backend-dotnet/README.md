# .NET backend

ASP.NET Core Web API (controllers → services → EF Core) with PostgreSQL,
implementing `api-spec/openapi.yaml`. Commands and conventions: `CLAUDE.md`.

Implemented so far: `GET /api/health`, `GET /api/products`, `GET /api/products/{id}`,
`GET /api/me`, with Clerk or development bearer tokens. The remaining endpoints
arrive in Phases 5–6 (see `docs/todo.md`).
