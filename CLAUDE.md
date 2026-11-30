# QuickCart

E-commerce storefront and seller dashboard for electronics. A portfolio project:
the Next.js frontend is a prototype running on dummy data, and a separate
ASP.NET Core backend (Postgres, Clerk auth, hosted on Azure) is planned, with a
Java (Spring Boot) version of the same API later.

## Layout

Current (before the Phase 0 restructure into `/frontend`, `/backend-dotnet`, `/api-spec`):

- `app/`: Next.js App Router pages; `app/seller/` is the seller dashboard
- `components/`: shared UI; `components/seller/` for the dashboard
- `context/AppContext.jsx`: global state (products, user, cart, `isSeller`)
- `assets/`: images, icons, and dummy data (`assets.js`)
- `lib/`: helpers (`authSeller.js` is an unused template leftover)
- `docs/`: project state files (see below)

## Commands

| Purpose | Command |
|---|---|
| Install | `npm ci` |
| Run locally | `npm run dev` (http://localhost:3000) |
| Build | `npm run build` |
| Lint | `npm run lint` (currently broken by a config error; see `docs/status.md`) |
| Test | none yet |

## Project rules

- The API contract is `api-spec/openapi.yaml` (once it exists). Every backend implements it exactly, and the frontend depends only on it, so backends stay interchangeable. Change the spec first, then the code.
- Backends calculate prices and order totals on the server; never trust amounts sent by the client.
- Keep the database plain Postgres (no host-specific extensions) so it can move between Azure, Supabase, or Neon.
- Never commit `.env` files. Add new variables to `.env.example` with empty values.

## State

Current state: `docs/status.md`. Backlog: `docs/todo.md`. Decisions: `docs/decisions.md`.
