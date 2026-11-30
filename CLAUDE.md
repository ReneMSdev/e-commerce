# QuickCart

E-commerce storefront and seller dashboard for electronics. A portfolio project:
the Next.js frontend is a prototype running on dummy data, and a separate
ASP.NET Core backend (Postgres, Clerk auth, hosted on Azure) is planned, with a
Java (Spring Boot) version of the same API later.

## Layout

- `frontend/`: Next.js app (own `CLAUDE.md` with commands)
- `api-spec/`: OpenAPI contract (`openapi.yaml`) shared by all backends, with lint and mock-server tooling
- `backend-dotnet/`: ASP.NET Core Web API (Phase 3; not started)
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
| All | Test | none yet |

## Project rules

- The API contract is `api-spec/openapi.yaml`. Every backend implements it exactly, and the frontend depends only on it, so backends stay interchangeable. Change the spec first, then the code.
- Backends calculate prices and order totals on the server; never trust amounts sent by the client.
- Keep the database plain Postgres (no host-specific extensions) so it can move between Azure, Supabase, or Neon.
- Never commit `.env` files. Add new variables to the app's `.env.example` with empty values.

## State

Current state: `docs/status.md`. Backlog: `docs/todo.md`. Decisions: `docs/decisions.md`.
