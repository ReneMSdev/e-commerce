# QuickCart

E-commerce storefront and seller dashboard for electronics. A portfolio project:
the Next.js frontend is a prototype running on dummy data, and a separate
ASP.NET Core backend (Postgres, Clerk auth, hosted on Azure) is planned, with a
Java (Spring Boot) version of the same API later.

## Layout

- `frontend/`: Next.js app (own `CLAUDE.md` with commands)
- `api-spec/`: OpenAPI contract shared by all backends (Phase 1; not written yet)
- `backend-dotnet/`: ASP.NET Core Web API (Phase 3; not started)
- `docs/`: project state files (see below)

## Commands

| Area | Purpose | Command |
|---|---|---|
| Frontend | Install | `cd frontend && npm ci` |
| Frontend | Run locally | `cd frontend && npm run dev` (http://localhost:3000) |
| Frontend | Build | `cd frontend && npm run build` |
| Frontend | Lint | `cd frontend && npm run lint` |
| All | Test | none yet |

## Project rules

- The API contract is `api-spec/openapi.yaml` (once it exists). Every backend implements it exactly, and the frontend depends only on it, so backends stay interchangeable. Change the spec first, then the code.
- Backends calculate prices and order totals on the server; never trust amounts sent by the client.
- Keep the database plain Postgres (no host-specific extensions) so it can move between Azure, Supabase, or Neon.
- Never commit `.env` files. Add new variables to the app's `.env.example` with empty values.

## State

Current state: `docs/status.md`. Backlog: `docs/todo.md`. Decisions: `docs/decisions.md`.
