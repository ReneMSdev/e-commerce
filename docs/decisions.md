# Decisions

Append-only log of choices made and why. Newest at the bottom. Don't edit old
entries: if a decision is reversed, add a new entry that references the old one.

<!-- Entry format:

## YYYY-MM-DD: Short title

**Decision:** what was chosen
**Alternatives:** what else was considered
**Why:** the reason, including constraints at the time

-->

## 2026-11-30: Keep the Next.js app as a frontend for a separate backend

**Decision:** Use the existing Next.js app purely as a client of a separate REST API. Drop the template's planned MongoDB and Inngest.
**Alternatives:** Build the backend inside Next.js (API routes, as the original template intended).
**Why:** The goal is to practice and show backend skills in .NET (and later Java). The frontend has no backend code, so nothing needs removing.

## 2026-11-30: .NET backend first, Java later

**Decision:** Build an ASP.NET Core Web API first; a Spring Boot version may follow, implementing the same API.
**Alternatives:** Java first; only one backend.
**Why:** The user sees .NET in Austin-area government job postings. A rough job-board check suggested Java has more listings overall, so a Java version stays on the list.

## 2026-11-30: Shared OpenAPI spec as the contract

**Decision:** Define the API in `api-spec/openapi.yaml` before writing a backend; every backend must match it.
**Alternatives:** Let the first backend's code define the API.
**Why:** Lets the frontend switch backends by changing one URL, gives agents a concrete target, and makes the Java port a translation.

## 2026-11-30: Backend structure

**Decision:** Single Web API project with controllers → services → EF Core, plus a test project.
**Alternatives:** Minimal APIs; a multi-project "clean architecture" solution.
**Why:** The layered controller style is what government and enterprise .NET teams use, without being over-engineered for a demo app.

## 2026-11-30: PostgreSQL

**Decision:** PostgreSQL via EF Core, using plain Postgres features only; Docker Postgres for local development.
**Alternatives:** SQL Server (common in government .NET shops); MongoDB (template's original plan).
**Why:** Free and easy to run on a Mac and to host; works with both EF Core and Spring Data. Staying on plain Postgres keeps a later move (to Supabase or Neon) or a switch to SQL Server cheap.

## 2026-11-30: Clerk for authentication

**Decision:** Clerk handles sign-in on the frontend. The backend validates Clerk JWTs with the standard JwtBearer middleware and Clerk's public keys, creates a local user on first request, and reads the seller role from Clerk public metadata.
**Alternatives:** ASP.NET Identity or Spring Security issuing their own tokens.
**Why:** Free tier covers a demo, avoids building sign-in screens, and the backend needs no Clerk SDK, so the Java version can do the same.

## 2026-11-30: Host everything on Azure

**Decision:** API on Azure Container Apps, Azure Database for PostgreSQL, frontend on Azure Static Web Apps (or App Service), deploys via GitHub Actions. Everything in one resource group with a budget alert.
**Alternatives:** Vercel + Google Cloud Run + Neon (about $0, no Azure); a single VPS.
**Why:** Azure is on the user's resume target for .NET roles. This is a portfolio project, not a real product: starting on the free trial and 12-month offers is acceptable. The Postgres server is the only real cost after the free year; if it becomes a problem, move the database to Supabase or mock it.

## 2026-11-30: Payments out of scope

**Decision:** Orders are placed without payment (cash on delivery), as the frontend already assumes.
**Alternatives:** Stripe integration.
**Why:** Keeps scope on the backend skills that matter for the job search.

## 2026-11-30: Untrack .env without rewriting history

**Decision:** Stop tracking `.env` and ignore `.env*` (except `.env.example`) going forward; leave commit 6e2d053 in history.
**Alternatives:** Rewrite `main` history to drop `.env` from every commit and force-push.
**Why:** Every secret value in that committed `.env` was empty, so history holds no real secrets. A rewrite would change every commit hash on `main` and require a force-push for no security gain.

## 2026-11-30: Upgrade Next.js 15.1.6 to 15.5.29

**Decision:** Upgrade `next` and `eslint-config-next` together to 15.5.29, the latest Next 15 release.
**Alternatives:** Latest 15.1 patch (15.1.12), which was tried and still failed lint; `next lint --no-cache` as a workaround; Next 16.
**Why:** `npm run lint` crashed because ESLint's cache can't serialize the parser exported by `eslint-config-next` 15.1.x, which lacks a `meta` block; 15.5.29 adds it. Staying on Next 15 avoids a major-version migration now, and the upgrade also picks up security fixes released after 15.1.

## 2026-11-30: Monorepo layout

**Decision:** One repo with `frontend/`, `api-spec/`, `backend-dotnet/` (later `backend-java/`) and shared `docs/`. Each app keeps its own `.gitignore` and `CLAUDE.md`; the root `.gitignore` covers env files and local Claude files.
**Alternatives:** Separate repos per app.
**Why:** The spec, both backends and the frontend change together; one repo keeps them in one commit and one set of state docs.

## 2026-11-30: API naming and data conventions

**Decision:** The spec uses REST-style names instead of the dummy data's MongoDB shapes: `id` (UUID) instead of `_id`/`__v`; `images` instead of `image`; `createdAt` (ISO 8601) instead of epoch-millisecond `date`; `postalCode` as a string instead of numeric `pincode`; lowercase status values (`placed`, `shipped`, ...) instead of display text. Money is a JSON number with at most two decimals, stored as a decimal type by backends. Errors are RFC 9457 problem details. Paths are prefixed with `/api`.
**Alternatives:** Keep the dummy data's field names so the frontend needs fewer changes.
**Why:** The dummy shapes are MongoDB artifacts that neither .NET nor Java would produce naturally. A numeric postal code drops leading zeros. ASP.NET Core and Spring both produce problem details out of the box. The frontend needs reworking in Phase 2 anyway.

## 2026-11-30: Server-side cart; orders placed from the cart

**Decision:** The cart is stored on the server (`PUT /api/cart/items/{productId}` sets a quantity; 0 removes). `POST /api/orders` takes only an `addressId`, builds the order from the user's cart with database prices, and empties the cart.
**Alternatives:** Keep the cart in the browser and send items (or items with prices) when placing an order.
**Why:** The cart survives refreshes and devices, and the client can never send prices or totals.

## 2026-11-30: Order totals match the current checkout display

**Decision:** `subtotal` = sum of offerPrice × quantity; `tax` = 2% of subtotal rounded down to a whole currency unit; shipping free; `amount` = subtotal + tax. Orders return all three.
**Alternatives:** Round tax to cents.
**Why:** It's what `components/OrderSummary.jsx` already shows, and the dummy order's 406.99 total (399.99 + 7) follows this rule. Changing it is a product decision for later, made in the spec first.

## 2026-11-30: Spec tooling: Redocly and Prism

**Decision:** `api-spec/` has its own `package.json` with Redocly CLI (`npm run lint`) and Prism (`npm run mock`, port 4010), pinned to exact versions.
**Alternatives:** Swagger editor only; a hand-written mock server; json-server.
**Why:** Redocly validates the spec and checks examples against their schemas. Prism serves the spec directly, validates requests and enforces the auth header, so the mock can't drift from the contract.

## 2026-11-30: Malformed IDs return 400; money has no multipleOf

**Decision:** A path ID that isn't a UUID gets 400; a well-formed ID that doesn't exist gets 404. The `Money` schema drops `multipleOf: 0.01`; "at most two decimals" is enforced by backends, which also write money as plain decimals (never `4E+2`).
**Alternatives:** 404 for malformed IDs (ASP.NET's behavior with a `{id:guid}` route constraint); keeping `multipleOf`.
**Why:** The independent verifier found the mock rejecting valid prices such as 19.99 and 4199.99: `multipleOf` on decimals fails under floating-point maths in JSON Schema validators. Malformed IDs had no defined response (Prism answered 422); 400 is what both ASP.NET model binding and Spring type conversion produce by default.

## 2026-11-30: Frontend applies cart quantities locally after a successful PUT

**Decision:** The frontend loads the cart once from `GET /api/cart`. After `PUT /api/cart/items/{id}` succeeds, it applies the quantity it sent instead of re-reading the returned cart. On failure it shows an error and leaves the cart unchanged.
**Alternatives:** Replace local state with the cart in each PUT response.
**Why:** The PUT sets an exact quantity, so on success the result is known. It also keeps the UI correct against the static mock, whose PUT response never changes.

## 2026-11-30: Mock-only switches for auth and uploads

**Decision:** Two temporary env vars: `NEXT_PUBLIC_DEV_TOKEN` (sent as the bearer token until Clerk) and `NEXT_PUBLIC_FAKE_UPLOADS` (skip the Cloudinary upload and use a placeholder image URL). Both are removed in Phases 4 and 6.
**Alternatives:** Hardcode a token; leave add-product untestable until Phase 6.
**Why:** Lets every page be exercised against the mock now, while keeping the real code paths (token provider, direct Cloudinary upload) in place and the switches off by default.

## 2026-11-30: Cart requests run one at a time

**Decision:** The frontend queues cart requests (initial load, then each change) and runs them in order, computing each new quantity from the latest cart when the request runs. Checkout totals are computed in whole cents.
**Alternatives:** Optimistic updates with rollback; debouncing clicks.
**Why:** The independent verifier showed quick clicks sending stale quantities (3, 4, 4 instead of 3, 4, 5) and an early click overwriting a not-yet-loaded cart. A queue fixes both with little code, and the cart is small, so waiting for each request is acceptable. Cents avoid `Math.floor(x * 100)` turning 19.99 into 19.98.

## 2026-11-30: .NET 10 LTS, EF Core 10, Postgres 17

**Decision:** Target .NET 10 (LTS) with EF Core 10 and Npgsql 10.0.x, PostgreSQL 17, xUnit with Testcontainers. Versions pinned exactly.
**Alternatives:** .NET 11 with Npgsql 11 (the newest NuGet release targets it); SQLite or an in-memory provider for tests.
**Why:** LTS has three years of support and is what government and enterprise shops adopt. Tests against real Postgres catch provider-specific behavior (arrays, numeric precision, time zones) that SQLite or in-memory would hide.

## 2026-11-30: Seed data in the initial migration

**Decision:** The 10 products from the old frontend dummy data are seeded with EF Core `HasData` in the `InitialCreate` migration, with fixed IDs (the first two match the spec examples). "Garmin Venu 2" is recategorized from Earphone to Watch.
**Alternatives:** A startup seeder; a SQL script.
**Why:** Every database built from migrations has the same catalog, including test databases, so tests can assert on known products. Fixed IDs keep links stable across rebuilds.

## 2026-11-30: Analyzer rules for generated code and tests

**Decision:** `.editorconfig` marks `**/Migrations/*.cs` as generated code and turns off CA1707 (no underscores in member names) under `tests/`. Everything else stays at `latest-recommended` with warnings as errors.
**Alternatives:** Lower the analysis level or drop warnings-as-errors.
**Why:** Generated migrations trip CA1861, and `Method_condition_result` is the standard xUnit naming style; both are false positives. The Dockerfile copies `.editorconfig`, so container builds apply the same rules.

## 2026-11-30: Auth pre-wired with development tokens until Clerk keys exist

**Decision:** The API validates bearer tokens with ASP.NET's JwtBearer: Clerk session tokens when `Auth:Authority` is set, otherwise tokens signed with a local development key (allowed only in Development and Testing; startup fails elsewhere). A Development-only `POST /api/dev/token` issues tokens for a demo customer or seller, and the frontend shows a matching dev sign-in menu. Users are created on first `/api/me`, keyed by the token's `sub`; the seller role is read from the token each request and not stored.
**Alternatives:** Wait for Clerk keys; mock auth entirely in the frontend; store roles in our database.
**Why:** Everything after signature and issuer checks (claims, user creation, policies, frontend guards) runs the same code with either issuer, so most of Phase 4 is real and tested now. Keeping the role in Clerk metadata avoids two sources of truth.

## 2026-11-30: Signed-out shoppers sign in before using the cart

**Decision:** Adding to the cart, checking out, saving an address or viewing orders asks the user to sign in first. There is no guest cart.
**Alternatives:** A browser-local cart merged into the account at sign-in.
**Why:** Simpler and matches the API (the cart is per account). A local cart can be added later without API changes.

## 2026-12-01: Checkout in one locked transaction

**Decision:** `POST /api/orders` runs in a transaction that first locks the user's row (`SELECT ... FOR UPDATE`), then reads the address and cart, prices the items from the database, inserts the order and empties the cart.
**Alternatives:** Serializable isolation with retries; an idempotency key from the client.
**Why:** Without the lock, a double-click or two tabs placed two orders from one cart (a test reproduces this when the lock is removed). The row lock is plain Postgres, needs no retry logic, and only serializes one user's own checkouts.

## 2026-12-01: Orders keep copies of the address and products

**Decision:** Orders store the delivery address and each item's product ID, name, first image and unit price as they were at checkout. Order items have no foreign key to products.
**Alternatives:** Reference the saved address and the live product.
**Why:** Editing or deleting an address or product later must not change what a past order shows or what it cost.

## 2026-12-01: Strict JSON numbers

**Decision:** The API's JSON settings use `JsonNumberHandling.Strict`.
**Alternatives:** ASP.NET's web default, which also reads numbers sent as strings (`"2"`).
**Why:** The spec types quantities and prices as numbers; accepting strings would let clients drift from the contract unnoticed (a test caught the default accepting `{"quantity":"2"}`).

## 2026-12-01: Products belong to sellers; order items remember the seller

**Decision:** Products have a nullable `seller_id` (null for the starter catalog). Order items copy the product's seller at checkout, and seller orders are the whole orders that contain at least one of their items.
**Alternatives:** Join order items to live products to find the seller.
**Why:** Order items keep no foreign key to products, so a later product change or removal must not move orders between sellers or hide them.

## 2026-12-01: Product images limited to allowed hosts

**Decision:** Product image URLs must be https on a configured host list (`Products:AllowedImageHosts`): `res.cloudinary.com` everywhere, plus `raw.githubusercontent.com` in Development for the starter catalog and fake uploads.
**Alternatives:** Accept any URL.
**Why:** Arbitrary URLs would let a seller point the store at any server (tracking, broken or hostile images), and Next.js only renders images from hosts listed in `next.config.mjs` anyway.

## 2026-12-01: Upload signature returns 503 when Cloudinary isn't configured

**Decision:** Added a 503 problem response to `createUploadSignature` in the spec; the API returns it when Cloudinary settings are missing. In fake-upload mode the frontend skips the signature call.
**Alternatives:** 500; signing with placeholder values.
**Why:** It's a configuration state, not a bug, and a clear 503 tells the developer exactly what's missing.

## 2026-12-01: Seller tests use their own database

**Decision:** Tests that create products run in a separate xUnit collection with its own API and Postgres container (`SellerApiFactory`).
**Alternatives:** Reset the shared database between tests (Respawn).
**Why:** Simplest way to keep the catalog tests' "exactly 10 products" assumption true; one extra container adds about a second.

## 2026-12-01: Cart changes share checkout's per-user lock

**Decision:** `PUT /api/cart/items/{id}` now runs in a transaction that takes the same `SELECT ... FOR UPDATE` lock on the user's row as checkout (extends "Checkout in one locked transaction").
**Alternatives:** Build the order with `DELETE ... RETURNING` so only the rows read are deleted.
**Why:** The Phase 5 review showed a cart change made during checkout could be answered "saved" and then lost (updating an existing cart row takes no lock on the user). With one lock, a change either lands before checkout and is in the order, or waits and applies to the new, empty cart, so what the user is told always matches what happened.

## 2026-12-01: Image URLs must be the store's own Cloudinary uploads

**Decision:** Product image URLs must be canonical https URLs of at most 2000 characters with no port or credentials, on an allowed host; on `res.cloudinary.com` the path must start with `/<store cloud>/image/upload/` (extends "Product images limited to allowed hosts").
**Alternatives:** Allow any URL on `res.cloudinary.com`.
**Why:** The Phase 6 review found other accounts' images and `image/fetch` URLs (which make Cloudinary proxy any remote image) were accepted, and that an image URL over 2000 characters made checkout fail with 500 when copied into the order. Requiring the canonical form means the URL that's checked is exactly the one stored.


## 2026-12-03: Azure resources in centralus

**Decision:** All Azure resources (Postgres, Container Apps, Static Web App, logs) are in centralus; the resource group stays in eastus.
**Alternatives:** eastus as originally chosen; northcentralus, westus3 or canadacentral.
**Why:** The free-trial subscription is blocked from creating Postgres servers in eastus, eastus2, westus2 and southcentralus ("Provisioning is restricted in this region"). The API belongs in the same region as its database, and Static Web Apps supports centralus. The resource group's region only holds metadata.

## 2026-12-03: Frontend as a static export on Static Web Apps

**Decision:** The frontend builds with `output: 'export'` and deploys as plain files to Azure Static Web Apps (Free). Product pages move from `/product/[id]` to `/product?id=...`; Clerk uses `@clerk/react` instead of `@clerk/nextjs`; images are unoptimized; trailing slashes on.
**Alternatives:** Static Web Apps' hybrid Next.js mode (preview, server rendering through managed functions); App Service running `next start`; Vercel.
**Why:** Every page already renders in the browser, so a server adds cost and moving parts for nothing; static hosting is Static Web Apps' fully supported mode. A static export can't serve dynamic path segments unknown at build time (products added later), so the ID moves to the query string. `@clerk/nextjs`'s provider uses server actions, which a static export can't have; the React SDK provides the same hooks and components in the browser.

## 2026-12-03: API image on GitHub Container Registry, pulled anonymously

**Decision:** The deploy workflow pushes the API image to `ghcr.io/renemsdev/quickcart-api`, and the package is public so the Container App pulls it without credentials.
**Alternatives:** Azure Container Registry; a private GHCR package with a stored read token.
**Why:** ACR Basic is about $5/month, the whole budget. The repo is already public, so a public image exposes nothing new, and no long-lived registry token has to be stored in Azure.

## 2026-12-03: Deployed migrations run from the deploy workflow

**Decision:** The workflow builds an EF Core migration bundle and runs it against the Azure database before switching the Container App to the new image. The runner's IP is added to the Postgres firewall for that step and removed afterwards; the connection string is read from the Container App's secret, so it's stored in one place.
**Alternatives:** `Database:MigrateOnStartup=true` in production; a Container Apps job; letting all IPs through the firewall.
**Why:** Keeps the existing rule that deployed environments migrate separately (a failed migration stops the deploy before the new code runs), with no standing firewall opening and no second copy of the database password.

## 2026-12-03: GitHub Actions signs in to Azure with OIDC

**Decision:** An Entra app with a federated credential for `repo:ReneMSdev/e-commerce:ref:refs/heads/main`, with Contributor on `quickcart-rg` only (not yet created).
**Alternatives:** A service principal with a client secret stored in GitHub; the Static Web Apps token alone with manual API deploys.
**Why:** No Azure password exists to leak or rotate, only the `main` branch of this repo can use it, and it can't touch anything outside the resource group.

## 2026-12-03: Pin the .NET SDK with global.json; stay on .NET 10

**Decision:** `backend-dotnet/global.json` pins SDK 10.0.404 with `rollForward: latestPatch`; CI's `setup-dotnet` reads the same file. Docker keeps the `sdk:10.0` and `aspnet:10.0` tags. The project stays on .NET 10 rather than moving to 11.
**Alternatives:** No pin (whatever SDK is newest on the machine); move everything to .NET 11.
**Why:** Without a pin this Mac built with the .NET 11 SDK, whose new analyzer rule (CA2026) broke the warnings-as-errors build, and tests could only run rolled forward onto the .NET 11 runtime, so local results didn't match what ships. Pinning makes local, CI and the image the same major version and analyzer set. .NET 10 is LTS (supported to 2028-11-14) and matches the earlier runtime decision; .NET 11 would need package upgrades and new analyzer fixes for little gain.

_2026-12-03 note on "GitHub Actions signs in to Azure with OIDC": the Entra app now exists (created after the entry was written)._
