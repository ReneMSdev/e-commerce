# .NET backend

ASP.NET Core Web API (controllers → services → EF Core) with PostgreSQL,
implementing `api-spec/openapi.yaml`. Commands and conventions: `CLAUDE.md`.

Implements every operation in the spec: health, products, `GET /api/me`
(Clerk or development bearer tokens), the cart, addresses, orders and the
seller endpoints.
