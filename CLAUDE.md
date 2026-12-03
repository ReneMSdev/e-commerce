# QuickCart

E-commerce storefront and seller dashboard for electronics. A portfolio project:
a Next.js frontend talking to an ASP.NET Core backend (Postgres; Clerk auth
pre-wired; Azure hosting planned) through a shared OpenAPI contract, with a Java
(Spring Boot) version of the same API later.

## Layout

- `frontend/`: Next.js app (own `CLAUDE.md` with commands)
- `api-spec/`: OpenAPI contract (`openapi.yaml`) shared by all backends, with lint and mock-server tooling
- `backend-dotnet/`: ASP.NET Core Web API (own `CLAUDE.md` with commands)
- `docker-compose.yml`: local Postgres and the API container
- `.github/workflows/deploy.yml`: deploys to Azure on push to `main` (resources and setup: `docs/azure-deploy.md`)
- `docs/`: project state files (see below)

## Commands

| Area | Purpose | Command |
|---|---|---|
| Frontend | Install | `cd frontend && npm ci` |
| Frontend | Run locally | `cd frontend && npm run dev` (http://localhost:3000) |
| Frontend | Build | `cd frontend && npm run build` |
| Frontend | Lint | `cd frontend && npm run lint` |
| API spec | Install | `cd api-spec && npm ci` |
| API spec | Lint / validate | `cd api-spec && npm run lint` |
| API spec | Mock server | `cd api-spec && npm run mock` (http://localhost:4010) |
| Backend | Database | `docker compose up -d db` (needs Docker; in cloud sessions start it first with `sudo dockerd > /tmp/dockerd.log 2>&1 &`) |
| Backend | Run | `cd backend-dotnet && dotnet run --project src/QuickCart.Api` (http://localhost:5000) |
| Backend | Build | `cd backend-dotnet && dotnet build` |
| Backend | Test | `cd backend-dotnet && dotnet test` (needs Docker) |
| All | Full stack in containers | `docker compose up -d --build` |

## Project rules

- The API contract is `api-spec/openapi.yaml`. Every backend implements it exactly, and the frontend depends only on it, so backends stay interchangeable. Change the spec first, then the code.
- Backends calculate prices and order totals on the server; never trust amounts sent by the client.
- Keep the database plain Postgres (no host-specific extensions) so it can move between Azure, Supabase, or Neon.
- Never commit `.env` files. Add new variables to the app's `.env.example` with empty values.

## State

Current state: `docs/status.md`. Backlog: `docs/todo.md`. Decisions: `docs/decisions.md`.
