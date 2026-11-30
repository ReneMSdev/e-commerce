# Status

_Last verified: 2026-11-30 at 90a307d + uncommitted verifier fixes_

Phases 0 (project setup) and 1 (API contract) are done: the Next.js app lives
in `frontend/`, and `api-spec/openapi.yaml` defines the API with a working mock
server. There is no backend yet. Next up: Phase 2, connecting the frontend to
the API (see `docs/todo.md`).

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
| Build | passing | `npm run build` in `frontend/`: compiled, 13/13 static pages (14e7e5b, 2026-11-30) |
| Lint | passing | `npm run lint` in `frontend/`: "No ESLint warnings or errors" (14e7e5b, 2026-11-30) |
| Runs | passing | `next start` + curl: all 10 routes return 200 (14e7e5b, 2026-11-30) |
| Tests | none | No test setup exists yet |

**Known issues:**
- `next lint` is deprecated in Next 15.5 and removed in Next 16; it still works, and migrating to the ESLint CLI is in `docs/todo.md` (Later).
- Page title still reads "QuickCart - GreatStack" (from the original template).
- `README.md` (now `frontend/README.md`) is the create-next-app boilerplate; there's no root README.

## API spec

**State:** `api-spec/openapi.yaml` (OpenAPI 3.1) defines 14 operations on 11
paths: health, products, `/me`, cart, addresses, orders, and seller products,
orders and upload signature. Bearer auth (Clerk token) everywhere except health
and products; errors are RFC 9457 problem details. Prism serves it as a mock on
port 4010, returning the spec's examples.

| Check | Result | Evidence |
|---|---|---|
| Lint / validate | passing | `npm run lint` in `api-spec/`: "Your API description is valid", 0 warnings, 1 intentional ignore; a copy with a broken example fails with exit 1 (uncommitted, 2026-11-30) |
| Mock server | passing | `npm run mock` + curl: all 14 operations return 200/201 with example data; 401 without token; 400 on invalid bodies and malformed IDs; prices like 19.99 and 4199.99 accepted (uncommitted, 2026-11-30) |

**Known issues:** the mock is static (writes don't change later reads) and can't
return 403, so the non-seller path can't be tested against it.

## Backend (.NET)

**State:** not started (`backend-dotnet/` holds a placeholder README). Planned:
ASP.NET Core Web API + PostgreSQL + Clerk auth, hosted on Azure (see
`docs/decisions.md`).
