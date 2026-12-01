# .NET backend

ASP.NET Core Web API (controllers → services → EF Core) with PostgreSQL,
implementing `api-spec/openapi.yaml`. Commands and conventions: `CLAUDE.md`.

Implemented so far: health, products, `GET /api/me` (Clerk or development
bearer tokens), the cart, addresses and orders. The seller endpoints arrive in
Phase 6 (see `docs/todo.md`).
