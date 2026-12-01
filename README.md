# QuickCart

An electronics storefront with a seller dashboard: a Next.js frontend and an
ASP.NET Core API that share one OpenAPI contract. A Java (Spring Boot) version
of the same API is planned, so the frontend can switch backends by changing
one URL.

This is a portfolio project. Current state, with evidence for every "works"
claim: [`docs/status.md`](docs/status.md).

## Architecture

```
Browser ── Next.js frontend (frontend/) ── Clerk (sign-in, pre-wired)
              │  fetch + bearer token
              ▼
          ASP.NET Core Web API (backend-dotnet/) ── PostgreSQL
              │
              └─ signs uploads ─► Cloudinary (images go browser → Cloudinary)
```

- **Contract first:** [`api-spec/openapi.yaml`](api-spec/openapi.yaml) defines every endpoint. The frontend talks only to it, and every backend implements it exactly. A Prism mock server serves it for frontend work.
- **Backend:** .NET 10, controllers → services → EF Core 10, PostgreSQL 17. Bearer-token auth (Clerk session tokens, or local development tokens until Clerk is configured). Prices and order totals are always computed on the server.
- **Tests:** integration tests against a real Postgres started by Testcontainers.
- **Hosting (planned):** Azure (Container Apps, Azure Database for PostgreSQL) with GitHub Actions.

## Run it locally

Needs Node 22, the .NET 10 SDK and Docker.

```sh
# 1. Database and API (development sign-in enabled)
docker compose up -d db
cd backend-dotnet && dotnet run --project src/QuickCart.Api      # http://localhost:5000

# 2. Frontend, in another terminal
cd frontend && npm ci
NEXT_PUBLIC_API_URL=http://localhost:5000 NEXT_PUBLIC_DEV_AUTH=true NEXT_PUBLIC_CURRENCY='$' npm run dev
# open http://localhost:3000 and use Account → "Sign in as demo customer/seller"
```

Or run the API and database in containers with `docker compose up -d --build`.
To work on the frontend without a backend, run the mock (`cd api-spec && npm ci && npm run mock`)
and point `NEXT_PUBLIC_API_URL` at http://localhost:4010.

Tests: `cd backend-dotnet && dotnet test` (needs Docker).

## Repository layout

| Folder | What |
|---|---|
| `frontend/` | Next.js 15 app (App Router, React 19, Tailwind) |
| `api-spec/` | OpenAPI 3.1 contract, Redocly lint, Prism mock |
| `backend-dotnet/` | ASP.NET Core API, EF Core migrations, xUnit tests, Dockerfile |
| `docs/` | Status, backlog, decision log, Clerk setup |

## Docs

- [`docs/status.md`](docs/status.md): what works now, with the command, result and commit for each claim
- [`docs/todo.md`](docs/todo.md): the phased plan and backlog
- [`docs/decisions.md`](docs/decisions.md): why things are the way they are
- [`docs/clerk-setup.md`](docs/clerk-setup.md): switching from development sign-in to Clerk
- [`docs/cloudinary-setup.md`](docs/cloudinary-setup.md): turning on real image uploads

The frontend started from the GreatStack "QuickCart" Next.js template; the API,
contract, auth and data layer are new.
