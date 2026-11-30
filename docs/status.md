# Status

_Last verified: 2026-11-30 at c9c0293 + uncommitted Phase 0 changes_

Phase 0 (project setup) is done: the Next.js app lives in `frontend/`, lint
and build pass, and template leftovers are gone. There is no backend yet. Next
up: Phase 1, the OpenAPI spec (see `docs/todo.md`).

## Frontend

**State:** Next.js 15.5 (App Router), React 19, Tailwind 3, in `frontend/`.
Customer pages (home, all products, product detail, cart, add address, order
placed, my orders) and a seller dashboard (add product, product list, orders).
All data comes from `assets/assets.js` dummy data, loaded in
`context/AppContext.jsx`, `app/my-orders/page.jsx`, `app/seller/orders/page.jsx`,
`app/seller/product-list/page.jsx` and `components/OrderSummary.jsx`. The cart
is in React state only, and forms don't submit anywhere. `isSeller` is
hardcoded to `true`.

| Check | Result | Evidence |
|---|---|---|
| Build | passing | `npm run build` in `frontend/`: compiled, 13/13 static pages (uncommitted, 2026-11-30) |
| Lint | passing | `npm run lint` in `frontend/`: "No ESLint warnings or errors" (uncommitted, 2026-11-30) |
| Runs | passing | `next start` + curl: all 10 routes return 200 (uncommitted, 2026-11-30) |
| Tests | none | No test setup exists yet |

**Known issues:**
- `next lint` is deprecated in Next 15.5 and removed in Next 16; it still works, and migrating to the ESLint CLI is in `docs/todo.md` (Later).
- Page title still reads "QuickCart - GreatStack" (from the original template).
- `README.md` (now `frontend/README.md`) is the create-next-app boilerplate; there's no root README.

## API spec

**State:** not started (`api-spec/` holds a placeholder README).

## Backend (.NET)

**State:** not started (`backend-dotnet/` holds a placeholder README). Planned:
ASP.NET Core Web API + PostgreSQL + Clerk auth, hosted on Azure (see
`docs/decisions.md`).
