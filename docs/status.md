# Status

_Last verified: 2026-12-03 at d7a107e_

Phases 0–3, 5 and 6 are done and independently reviewed. Phase 4 (auth):
real Clerk sign-in works locally against the .NET API (2026-12-02); its
follow-ups are in `docs/todo.md`. The .NET API implements every operation in
the spec (catalog, account, cart, addresses, orders, seller dashboard), and
the frontend works end to end against it. Unverified until an account exists:
real Cloudinary uploads (`docs/cloudinary-setup.md`; deferred). Phase 7
(Azure): the site is live at https://techmart.renemsdev.com
and every push to `main` deploys; checkout on the live site is still untested
(see Deployment below). The store's name in the UI is TechMart.

## Frontend

**State:** Next.js 15.5 (App Router), React 19, Tailwind 3, in `frontend/`.

- Pages: home, all products, product detail (`/product?id=...`), cart, add
  address, order placed, my orders; seller dashboard (add product, product
  list, orders).
- Built as a static export (`output: 'export'`, trailing slashes, images
  unoptimized) for Azure Static Web Apps; every page renders in the browser.
  `npm run start` doesn't work with a static export; serve `out/` instead.
- All data goes through `lib/api.js` (a function for each spec operation the
  UI uses, plus the development-only `devToken`); no page imports the old
  dummy data.
- Sign-in (`context/AuthContext.jsx`): Clerk (`@clerk/react`) when its publishable key is set;
  otherwise development sign-in against the .NET API
  (`NEXT_PUBLIC_DEV_AUTH=true`); otherwise a static token for the mock.
  Signed-out shoppers are asked to sign in to use the cart, checkout,
  addresses or orders; the seller area shows only for sellers.
- Cart changes run one at a time in click order; checkout totals are computed
  in cents with the spec's rule; after a failed order the cart reloads.
- Product images upload from the browser straight to Cloudinary
  (`lib/uploads.js`); `NEXT_PUBLIC_FAKE_UPLOADS=true` skips the upload for
  testing.

| Check | Result | Evidence |
|---|---|---|
| Build | passing | `npm run build`: static export, 14/14 pages, `out/product/index.html` present (39278bf, 2026-12-03) |
| Lint | passing | `npm run lint`: "No ESLint warnings or errors" (39278bf, 2026-12-03) |
| Tests | none in repo | Browser checks are Playwright scripts kept outside the repo (committing them is in `docs/todo.md`); results below |
| Against the mock API | passing | 24/24 flow checks across every page; regressions 18/19 on the first run (the unavailable-product row check timed out once) and 19/19 on three reruns (78610f9, 2026-12-01) |
| Sign-in against the .NET API | passing | 18/18: signed-out guards, sign in as customer and seller, session survives reload, sign out (53f76c5, 2026-12-01) |
| Phase 2 review | passing | Independent review: 30/30 against the mock; pages survive the API being down (85805a1). Its 3 must-fix bugs fixed in d6db1d9 |
| Phase 4 review | passing | Its 2 UI bugs (stale `/api/me` after a user switch; silent rejected session) fixed with browser regression tests that fail without the fix (04f5a04, 2026-11-30) |
| Clerk mode | passing (manual) | Real Clerk development instance, frontend `npm run dev` + API container in Clerk mode: signed in through Clerk; API accepted the token and created the `users` row (`external_id` = Clerk user id); after setting `role: seller` in public metadata and signing in again, the Seller Dashboard appeared (5f7385f, 2026-12-02). Checked by hand, no automated test |
| Static export with Clerk | passing (manual) | On the live site: Clerk sign-in through `@clerk/react` with the real account, Seller Dashboard shown for the seller role, `/product/?id=` page, cart; no console errors (362671c, 2026-12-03). Checked by hand |

**Known issues:**
- Validation errors show as one generic message; the fields that failed aren't shown.
- Order pages have no empty-state message.
- `next lint` is deprecated (removed in Next 16); migrating to the ESLint CLI is in `docs/todo.md`.

## API spec

**State:** `api-spec/openapi.yaml` (OpenAPI 3.1): 14 operations on 11 paths
(health, products, `/me`, cart, addresses, orders, seller products, seller
orders, upload signature). Bearer auth everywhere except health and products,
with the token claims backends rely on documented in the security scheme.
Errors are RFC 9457 problem details. Prism serves it as a mock on port 4010.

| Check | Result | Evidence |
|---|---|---|
| Lint / validate | passing | `npm run lint`: valid, 0 warnings, 1 intentional ignore (53f76c5, 2026-12-01). Invalid examples fail lint (rule set to error) |
| Mock server | passing | All 14 operations answer with example data; 401 without a token; 400 on invalid input (3624135, 2026-11-30; exercised again by the mock browser suites at 78610f9) |

**Known issues:** the mock is static (writes don't change later reads) and
can't return 403, so the non-seller path can't be tested against it. Lists
aren't paginated (`docs/todo.md`).

## Backend (.NET)

**State:** ASP.NET Core Web API on .NET 10, EF Core 10 + Npgsql, PostgreSQL
17, in `backend-dotnet/` (controllers → services → EF Core).

- **Catalog:** `GET /api/health`; `GET /api/products` (newest first, optional
  `category`; an unknown, wrong-case, empty or repeated category is 400);
  `GET /api/products/{id}` (malformed id 400, unknown 404). CORS allows only
  the configured origins (http://localhost:3000 in Development settings only;
  other environments must set `Cors:AllowedOrigins`).
- **Auth:** bearer tokens from Clerk (`Auth:Authority`) or, in Development and
  Testing only, locally signed development tokens (`Auth:DevSigningKey`,
  issued by the Development-only `POST /api/dev/token`). `GET /api/me`
  creates the local user on first call and keeps name/email/image current;
  `isSeller` comes from the token's `role` claim. A `Seller` policy guards the
  seller endpoints.
- **Cart:** stored per user; `PUT` sets a quantity (0 removes, 1–99) with an
  upsert.
- **Addresses:** per user, validated per the spec, trimmed, oldest first.
- **Orders:** checkout builds the order from the cart with database prices,
  applies the spec's totals rule (`Domain/OrderTotals.cs`), copies the address
  and each product's name/image/price/seller, and empties the cart, in one
  transaction. Checkouts and cart changes take the same per-user row lock
  (`Services/UserLock.cs`), so double checkouts place one order and a cart
  change is never reported saved and then lost. Totals over the column
  maximum are a 400.
- **Seller:** products belong to the seller who adds them; input is checked
  against the spec (exact category, prices ≥ 0 with at most two decimals,
  offer ≤ price, 1–4 images). Image URLs must be canonical https, at most
  2000 characters, on an allowed host, and on `res.cloudinary.com` only the
  store's own uploads (`Services/ProductSettings.cs`, `ImageUrlPolicy`).
  Seller orders are the whole orders containing the seller's products. Upload
  signatures follow Cloudinary's signed-upload scheme (503 when Cloudinary
  isn't configured). The starter catalog has no seller; `SeedData` is frozen.
- **Input hardening:** strict JSON numbers; camelCase validation keys (except
  JSON-parse errors, keyed like `$.quantity`); control characters rejected in
  request text fields (address fields, product name and description; token
  claims aren't checked); timestamps stored at database precision.
- **Migrations:** `InitialCreate` (products + 10 seeded), `AddUsers`,
  `AddCartAddressesOrders` (with checks on quantities and
  `amount = subtotal + tax`), `AddSellers` (seller columns, product price and
  image checks; its 10 seed-row updates set the new column to null, a no-op).
- **Runs** with `dotnet run` against `docker compose up -d db`, or fully in
  containers with `docker compose up` (ports bound to localhost).

| Check | Result | Evidence |
|---|---|---|
| Build | passing | `dotnet build`, warnings as errors: 0 warnings on SDK 10.0.404, pinned by `global.json` (2026-12-03). Before 39278bf the test project failed to build with the .NET 11 SDK (CA2026) |
| Tests | passing | `dotnet test`: 137 passed on .NET 10 (runtime 10.0.15) against Postgres 17 via Testcontainers (2026-12-03, SDK pinned by `global.json`), including unit tests for the image URL policy. Seller tests use their own database so catalog tests keep exactly 10 products. Mutations caught across phases include: no `[Authorize]`, no email-claim check, no Seller policy, sellers seeing all orders, no row lock, lock taken after reading the cart, cart change without the lock, cross-user cart remove and checkout delete, address ownership, wrong address field copied, list price charged, image-host check, store-account check (6 tests fail without it) and canonical-URL check (5 fail) |
| Migrations in sync | passing | `dotnet ef migrations has-pending-model-changes`: "No changes" (2026-12-03) |
| Contract | passing | Prism proxy (`--errors`), no response violations: health and products (cd6c7d0); me, cart, addresses, orders (99978d7, confirmed by the Phase 5 review); all four seller operations incl. 400s, 403s and the 503 (53f76c5) |
| Customer journey | passing | Browser, dev sign-in + API + Postgres: cart survives reload; checkout $799.98 + $15.00 = $814.98; address; order; stored amount matches the display; cart emptied; My Orders. 10 counted checks (an 11th can't fail and isn't counted) (53f76c5, 2026-12-01) |
| Seller journey | passing | Browser, fake uploads: seller adds a product with an image; it shows in their list, the store and its page; a customer buys it; the order reaches that seller. 9/9 (53f76c5, 2026-12-01) |
| Phase 3 review | passing | All claims confirmed at cd6c7d0; follow-ups in a6d76a0 |
| Phase 4 review | passing | Hostile tokens (alg:none, wrong key, future nbf, no exp/sub/email) all 401; production guards hold; 30 concurrent first sign-ins → one user (3624135). Hardening follow-ups in 04f5a04 |
| Phase 5 review | passing | 641 orders through the real API matched the frontend's totals display exactly; 10×20 parallel checkouts placed one order each; no cross-user access (99978d7). Its must-fix race (cart change lost during checkout) and most other findings fixed in b18883e; the minor spec gaps it found are in `docs/todo.md` |
| Phase 6 review | passing | Access control holds (customers 403, forged and wrong-case roles refused, sellers isolated, body can't set the owner); signature matches Cloudinary's documented example; migration applied cleanly to a Phase 5 database (78610f9). Its must-fixes (image URL length broke checkout; any Cloudinary account and `image/fetch` URLs accepted) fixed in 53f76c5, which also rejects non-canonical URLs, ports and whitespace |
| Container | passing | Committed Dockerfile built on macOS (Docker Desktop) with `docker compose up -d --build api`; health ok, 10 products, `/api/me` 401 without a token, `/api/dev/token` 404 in Clerk mode (5f7385f, 2026-12-02). On 2026-12-02 this Mac had only the .NET 9 SDK; it now has 9, 10.0.404 and 11, and `global.json` selects 10 (2026-12-03) |

**Known issues:**
- Real Cloudinary uploads are untested (no account yet); signatures are checked against an independent recomputation, and browser tests use fake uploads. Signed uploads aren't limited by file type, size or rate yet (`docs/todo.md`).
- Clerk token validation (`Auth:Authority`, JWKS, `azp`) works against a real Clerk development instance (checked by hand, 2026-12-02) but has no automated test (`docs/todo.md`).
- A rejected token is only explained in the API log at Information level for `Microsoft.AspNetCore.Authentication` (hidden by default). Set `Logging__LogLevel__Microsoft.AspNetCore.Authentication=Information` to see why.
- List endpoints aren't paginated.
- On a brand-new database, EF Core logs one "Failed executing DbCommand" while it checks for the migrations table; harmless.

## Deployment (Azure)

**State:** live since 2026-12-03 in `quickcart-rg`; details and settings in
`docs/azure-deploy.md`. Everything is in **centralus** (the free trial blocks
Postgres in eastus and three other US regions).

- **Site:** https://techmart.renemsdev.com (custom domain, Azure-managed
  HTTPS), also https://purple-tree-09495f310.8.azurestaticapps.net (Static Web
  App `quickcart-web`, Free; static export of `frontend/`).
- **API:** https://quickcart-api.proudmoss-be5d1344.centralus.azurecontainerapps.io
  (Container App `quickcart-api`, scale 0–1, so the first request after a
  quiet period takes a few seconds).
- **Database:** `quickcart-db-e41fb4`, PostgreSQL 17, B1ms, 32 GB, TLS
  required, firewall allows Azure services only; migrated by the workflow.
- **Deploys:** `.github/workflows/deploy.yml` on every push to `main`: API
  tests and migration check → image to GHCR (public package) → EF migration
  bundle against Azure Postgres (runner IP allowed for that step only) → new
  Container App image and a smoke request → frontend upload. GitHub signs in
  to Azure with OIDC (`quickcart-github-deploy`, Contributor on the resource
  group only).
- **Subscription:** still a free trial; upgrading to pay-as-you-go before it
  ends is in `docs/todo.md`. Budget $5/month with email alerts.

| Check | Result | Evidence |
|---|---|---|
| Deploy workflow | passing | Run 47058269293 (362671c): all four jobs succeeded, migrations applied, smoke request ok. Run 47061986659 (d7a107e) succeeded too. The first run (47056800226) failed building the migration bundle; fixed in 362671c |
| Live API | passing | `/api/health` ok; `/api/products` returns the 10 seeded products; `/api/me` 401 without a token; `/api/dev/token` 404; CORS allows only the site's origin (362671c, 2026-12-03) |
| Live site | passing (manual) | Pages 200, unknown path 404, security headers set; products and product page load from the API; Clerk sign-in, seller role and cart work in Chrome (362671c, 2026-12-03). Title "TechMart", new footer and newsletter text served after d7a107e |
| Custom domain | passing | `techmart.renemsdev.com` status Ready; HTTPS 200 with a valid certificate; API CORS allows it (and still the old origin, not others); in Chrome products load and the Clerk sign-in window opens ("Sign in to TechMart"), no console errors (2026-12-03). Signing in on the new domain not yet tried |
| Live checkout | **unverified** | Address, place order, My Orders and seller Orders not yet tried on the live site |
| Live image upload | **unverified** (expected to fail) | Cloudinary isn't configured on the deployed API (deferred) |
| Cost | **unverified** | Not yet checked in Cost Management |
