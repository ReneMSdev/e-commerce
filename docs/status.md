# Status

_Last verified: 2026-11-30 at cd6c7d0 + uncommitted verifier follow-ups_

Phases 0–3 are done: the frontend in `frontend/` talks to the API defined in
`api-spec/openapi.yaml`, and the .NET backend in `backend-dotnet/` now serves
the product catalog from Postgres. The other endpoints (account, cart,
addresses, orders, seller) still exist only in the mock. Next up: Phase 4,
Clerk auth (see `docs/todo.md`).

## Frontend

**State:** Next.js 15.5 (App Router), React 19, Tailwind 3, in `frontend/`.
Customer pages (home, all products, product detail, cart, add address, order
placed, my orders) and a seller dashboard (add product, product list, orders).
All data comes from the API through `lib/api.js`: products, the signed-in user
(`isSeller` from `/api/me`), the server-side cart, addresses, orders, and seller
products and orders. The add-address, place-order and add-product forms submit
to the API; product images upload directly to Cloudinary. No file imports the
dummy data any more. Until Clerk (Phase 4), protected calls send a placeholder
token from `NEXT_PUBLIC_DEV_TOKEN`.

| Check | Result | Evidence |
|---|---|---|
| Build | passing | `npm run build` in `frontend/`: compiled, 13/13 static pages (uncommitted, 2026-11-30) |
| Lint | passing | `npm run lint` in `frontend/`: "No ESLint warnings or errors" (uncommitted, 2026-11-30) |
| Against mock API | passing | Playwright scripts (not in the repo) against a production build + Prism: 24/24 flow checks across every page (browse, add to cart, quantity, remove, place order, add address, my orders, seller list/orders/add product), 0 console errors; 19/19 regression checks for the verifier's findings (quantity box, quick clicks, add before cart loads, product page by id and bad id, Buy now on failure, non-JSON errors, unavailable products, cent-accurate totals) (uncommitted, 2026-11-30) |
| Independent review | passing | Verifier's own Playwright run: 30/30 against the mock; pages survive the API being down (85805a1, 2026-11-30). Its 3 must-fix bugs are fixed and covered by the regression checks above |
| Tests | none | No test suite in the repo yet |

**Known issues:**
- Real Cloudinary uploads are unverified: testing used `NEXT_PUBLIC_FAKE_UPLOADS=true`, since the mock's signature isn't valid at Cloudinary (Phase 6).
- Signed-out visitors can't use the cart once a real backend requires sign-in; the decision is open (`docs/todo.md`, Phase 4).
- Seller pages don't check `isSeller` themselves; a non-seller who opens them gets the API's 403 as an error message.
- Order pages have no empty-state message.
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

**State:** ASP.NET Core Web API on .NET 10 with EF Core 10 + Npgsql and
PostgreSQL 17, in `backend-dotnet/` (controllers → services → EF Core).
Implemented: `GET /api/health`, `GET /api/products` (newest first, optional
`category` filter; an unknown, empty or repeated category is 400), `GET /api/products/{id}`
(malformed id 400, unknown 404), problem-details errors, CORS for
http://localhost:3000. One migration (`InitialCreate`) creates `products` and
seeds the 10 products from the old dummy data. Runs with `dotnet run` against
`docker compose up -d db`, or fully in containers with `docker compose up`.

| Check | Result | Evidence |
|---|---|---|
| Build | passing | `dotnet build`: Build succeeded, warnings as errors (uncommitted, 2026-11-30) |
| Tests | passing | `dotnet test`: 14 passed, 0 failed, against Postgres 17 via Testcontainers (uncommitted, 2026-11-30). Mutations caught: sort order, `:guid` route constraint, numeric category, string enums, open CORS (1–2 failing tests each) |
| Independent review | passing | Verifier confirmed all Phase 3 claims at cd6c7d0, no must-fix issues; its follow-ups (strict `category`, teardown order, log noise) are in this change |
| Migrations in sync | passing | `dotnet ef migrations has-pending-model-changes`: "No changes" (uncommitted, 2026-11-30) |
| Contract | passing | Prism proxy (`prism proxy openapi.yaml http://localhost:5000 --errors`): no response violations for health, list, filtered list, and get-by-id (uncommitted, 2026-11-30) |
| Container | passing | `docker compose up`: API image (352MB, non-root uid 1654) migrates and serves 10 products from Postgres (uncommitted, 2026-11-30) |
| Frontend on real API | passing | Playwright against a frontend build with `NEXT_PUBLIC_API_URL=http://localhost:5000` on port 3000: 7/7 checks (home and all-products show the 10 seeded products, product page by id, unknown id message, no calls to the mock, no page errors) (uncommitted, 2026-11-30) |

**Known issues:**
- Only the product and health endpoints exist; `/api/me`, cart, addresses, orders and seller endpoints return 404 until Phases 4–6, so against the real API the frontend browses as a guest and the cart doesn't work.
- The container image was verified here with a sandbox-only copy of the Dockerfile that trusts this cloud environment's HTTPS proxy (needed for `dotnet restore` inside `docker build`); the committed Dockerfile is unchanged by that and not yet built anywhere else.
- On a brand-new database, EF Core logs one "Failed executing DbCommand" while it checks for the migrations table before creating it; harmless.
