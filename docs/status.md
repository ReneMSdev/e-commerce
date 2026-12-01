# Status

_Last verified: 2026-12-01 at 78610f9 + uncommitted Phase 5 and 6 review fixes_

Phases 0–3, 5 and 6 are done, and Phase 4 (auth) is pre-wired. The .NET API
now implements every operation in the spec: catalog, account, cart,
addresses, orders, and the seller dashboard (list and add products, seller
orders, upload signatures). The frontend works end to end against it with
development sign-in. Unverified until keys exist: real Clerk sign-in
(`docs/clerk-setup.md`) and real Cloudinary uploads
(`docs/cloudinary-setup.md`). Next up: Phase 7, deploying to Azure (see
`docs/todo.md`).

## Frontend

**State:** Next.js 15.5 (App Router), React 19, Tailwind 3, in `frontend/`.
Customer pages (home, all products, product detail, cart, add address, order
placed, my orders) and a seller dashboard (add product, product list, orders).
All data comes from the API through `lib/api.js`: products, the signed-in user
(`isSeller` from `/api/me`), the server-side cart, addresses, orders, and seller
products and orders. The add-address, place-order and add-product forms submit
to the API; product images upload directly to Cloudinary. No file imports the
dummy data any more. Sign-in (`context/AuthContext.jsx`) has three modes: Clerk
(when its publishable key is set), development sign-in against the .NET API
(`NEXT_PUBLIC_DEV_AUTH=true`), or a static token for the mock. Signed-out
shoppers are asked to sign in when they use the cart, checkout, addresses or
orders; the seller area shows only for sellers.

| Check | Result | Evidence |
|---|---|---|
| Build | passing | `npm run build` in `frontend/`: compiled, 13/13 static pages (3624135, 2026-11-30) |
| Lint | passing | `npm run lint` in `frontend/`: "No ESLint warnings or errors" (3624135, 2026-11-30) |
| Against mock API | passing | Playwright scripts (not in the repo) against a production build + Prism: 24/24 flow checks across every page (browse, add to cart, quantity, remove, place order, add address, my orders, seller list/orders/add product), 0 console errors; 19/19 regression checks for the verifier's findings (quantity box, quick clicks, add before cart loads, product page by id and bad id, Buy now on failure, non-JSON errors, unavailable products, cent-accurate totals) (3624135, 2026-11-30) |
| Dev sign-in against .NET API | passing | Playwright, frontend with `NEXT_PUBLIC_DEV_AUTH=true` + `dotnet run` API + Postgres: 18/18 (signed-out guards on cart, orders, seller area; sign in as customer and seller; `/api/me` with bearer token; session survives reload; sign out) (3624135, 2026-11-30) |
| Mock mode after auth changes | passing | Earlier suites rebuilt against Prism: 24/24 flows, 19/19 regressions (3624135, 2026-11-30) |
| Auth review | passing | Independent security review of 3624135: hostile tokens (alg:none, wrong key, future nbf, no exp/sub/email) all 401; production guards hold; 30 concurrent first calls → one user. Its two UI bugs (stale `/api/me` after a user switch; silent rejected session) are fixed, each with a browser regression test that fails without the fix (04f5a04, 2026-11-30) |
| Clerk mode | unverified | Built with a fake publishable key: store renders, no page errors, Clerk's script requested from the key's domain (blocked in this sandbox). Real Clerk sign-in needs keys (3624135, 2026-11-30) |
| Independent review | passing | Verifier's own Playwright run: 30/30 against the mock; pages survive the API being down (85805a1, 2026-11-30). Its 3 must-fix bugs are fixed and covered by the regression checks above |
| Tests | none | No test suite in the repo yet |

**Known issues:**
- Real Cloudinary uploads are unverified: testing used `NEXT_PUBLIC_FAKE_UPLOADS=true`, since the mock's signature isn't valid at Cloudinary (Phase 6).
- Order pages have no empty-state message.
- `next lint` is deprecated in Next 15.5 and removed in Next 16; it still works, and migrating to the ESLint CLI is in `docs/todo.md` (Later).
- Page title still reads "QuickCart - GreatStack" (from the original template).

## API spec

**State:** `api-spec/openapi.yaml` (OpenAPI 3.1) defines 14 operations on 11
paths: health, products, `/me`, cart, addresses, orders, and seller products,
orders and upload signature. Bearer auth (Clerk token) everywhere except health
and products; errors are RFC 9457 problem details. Prism serves it as a mock on
port 4010, returning the spec's examples.

| Check | Result | Evidence |
|---|---|---|
| Lint / validate | passing | `npm run lint` in `api-spec/`: "Your API description is valid", 0 warnings, 1 intentional ignore; a copy with a broken example fails with exit 1 (3624135, 2026-11-30) |
| Mock server | passing | `npm run mock` + curl: all 14 operations return 200/201 with example data; 401 without token; 400 on invalid bodies and malformed IDs; prices like 19.99 and 4199.99 accepted (3624135, 2026-11-30) |

**Known issues:** the mock is static (writes don't change later reads) and can't
return 403, so the non-seller path can't be tested against it.

## Backend (.NET)

**State:** ASP.NET Core Web API on .NET 10 with EF Core 10 + Npgsql and
PostgreSQL 17, in `backend-dotnet/` (controllers → services → EF Core).
Implemented: seller endpoints under the `Seller` policy: `GET/POST
/api/seller/products` (products belong to the seller who adds them; input
validated per the spec: exact category, prices ≥ 0 with at most two decimals,
offer ≤ price, 1–4 https images on an allowed host), `GET /api/seller/orders`
(whole orders that contain the seller's products; order items record the
seller at checkout), and `POST /api/seller/uploads/signature` (Cloudinary
signed-upload parameters; 503 when Cloudinary isn't configured). Products
have database checks for prices and image count. The starter catalog has no
seller, and `SeedData` is frozen. Also the cart (`GET /api/cart`, `PUT /api/cart/items/{id}`; stored
per user, set-quantity semantics with an upsert, 0 removes, 1–99), addresses
(`GET`/`POST /api/addresses`; validated, trimmed, oldest first), and orders
(`GET`/`POST /api/orders`): an order is built from the cart with database
prices in one transaction that locks the user's row (simultaneous checkouts
place one order), copies the address and product name/image/price, applies the
spec's totals rule (`Domain/OrderTotals.cs`), and empties the cart. JSON
numbers are strict (`"2"` is not a number). Also `GET /api/me` (creates the local user from the token's claims on
first call, updates name/email/image when they change; `isSeller` from the
`role` claim), bearer-token auth (Clerk via `Auth:Authority`, or development
tokens via `Auth:DevSigningKey` in Development/Testing only), a `Seller`
authorization policy, and a Development-only `POST /api/dev/token`.
Also `GET /api/health`, `GET /api/products` (newest first, optional
`category` filter; an unknown, empty or repeated category is 400), `GET /api/products/{id}`
(malformed id 400, unknown 404), problem-details errors, CORS for
http://localhost:3000. Migrations: `InitialCreate` (products, seeded with the 10 products from the
old dummy data), `AddUsers` (users, unique on the token subject) and
`AddCartAddressesOrders` (cart_items, addresses, orders with the address copy,
order_items; check constraints on quantities and `amount = subtotal + tax`)
and `AddSellers` (seller on products and order items, product price and image
checks; it also rewrites the 10 seed rows' new `seller_id` to null, a no-op). Runs with `dotnet run` against
`docker compose up -d db`, or fully in containers with `docker compose up`.

| Check | Result | Evidence |
|---|---|---|
| Build | passing | `dotnet build`: Build succeeded, warnings as errors (uncommitted review fixes, 2026-12-01) |
| Tests | passing | `dotnet test`: 137 passed, 0 failed (uncommitted review fixes, 2026-12-01), including image URL policy unit tests; dropping the store-account path check fails 6 tests, dropping the canonical-form check fails 5. Phase 5 review mutations now caught: cross-user cart remove, cross-user checkout delete, wrong address field copied, checkout lock taken after reading the cart, cart change without the user lock (1 test each). At 78610f9: 100 passed; Phase 6 mutations caught: no Seller policy (4 tests), sellers seeing all orders, no image-host check (2 tests). Seller tests run against their own API and database so the catalog tests keep exactly 10 products |
| Migrations in sync | passing | `dotnet ef migrations has-pending-model-changes`: "No changes" (78610f9, 2026-12-01) |
| Contract | passing | Prism proxy (`prism proxy openapi.yaml <api> --errors`), no response violations: health and products (cd6c7d0, 2026-11-30); me, cart get/set/404, addresses list/create, orders place/empty-cart 400/list (99978d7, 2026-12-01; also confirmed by the Phase 5 review). Seller operations: list/create (201 and 400s)/orders/upload signature (503 without Cloudinary), customer 403s (uncommitted review fixes, 2026-12-01) |
| Seller journey on real API | passing | Playwright, dev sign-in + fake uploads + API + Postgres: 9/9 (seller adds a product with an image; it shows in the seller list, the store and its product page; a customer buys it; the order shows in that seller's orders; no failed calls) (78610f9, 2026-12-01) |
| Customer journey on real API | passing | Playwright, dev sign-in + API + Postgres: 10 checks pass (cart from the API survives reload; checkout $799.98 + $15.00 = $814.98; add address; place order; stored amount 814.98 matches the display; cart emptied; My Orders shows it; no failed calls). An 11th check in the script can't fail and isn't counted (99978d7, 2026-12-01) |
| Phase 5 review | passing | Independent review of 99978d7: 641 orders through the real API matched the frontend's totals display exactly (0 mismatches); 10×20 parallel checkouts placed one order each; no cross-user access. Its must-fix race (a cart change during checkout reported as saved, then lost) is fixed: cart changes take the same per-user lock as checkout, with a test that holds the lock and fails if the change doesn't wait. Also fixed: cross-user delete tests, NUL characters 400 (was 500), totals over the column maximum 400 (was 500), camelCase validation keys, `createdAt` identical in POST and GET, cart refetch after a failed order (uncommitted review fixes, 2026-12-01) |
| Phase 6 review | passing | Independent review of 78610f9: customers get 403 on all seller operations, forged/capitalized roles refused, sellers isolated from each other, extra body fields can't change the owner, signature matches Cloudinary's documented example, AddSellers applied cleanly to a Phase 5 database with an order. Its must-fixes are fixed: image URLs are limited to 2000 characters (a longer one made checkout fail with 500) and to the store's own Cloudinary uploads (other accounts and `image/fetch` proxy URLs were accepted); also non-canonical URLs, ports and whitespace. Seller, customer and sign-in browser suites rerun against the fixes: 9/9, 10 counted checks, 18/18 (uncommitted review fixes, 2026-12-01) |
| Phase 3 review | passing | Verifier confirmed all Phase 3 claims at cd6c7d0, no must-fix issues; follow-ups (strict `category`, teardown order, log noise) in a6d76a0 |
| Container | passing | `docker compose up`: API image (352MB, non-root uid 1654) migrates and serves the products (cd6c7d0, 2026-11-30; image built from a sandbox-only copy of the Dockerfile, see known issues). Not rebuilt since |
| Mock suites | passing | 24/24 flows; regressions 18/19 on the first run (the unavailable-product row check timed out once) and 19/19 on three reruns (78610f9, 2026-12-01) |

**Known issues:**
- Real Cloudinary uploads are untested (no account yet); the signature is checked against an independent recomputation of Cloudinary's scheme, and browser tests use fake uploads.
- Clerk token validation (`Auth:Authority`, JWKS, `azp`) is configured but untested against a real Clerk instance; the dev-token path shares everything after signature and issuer checks.
- The container image was verified here with a sandbox-only copy of the Dockerfile that trusts this cloud environment's HTTPS proxy (needed for `dotnet restore` inside `docker build`); the committed Dockerfile is unchanged by that and not yet built anywhere else.
- On a brand-new database, EF Core logs one "Failed executing DbCommand" while it checks for the migrations table before creating it; harmless.
