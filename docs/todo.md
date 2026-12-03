# TODO

Each phase is done only when its "done when" check has been run and verified.

## Now

**Phase 4: Auth with Clerk** (real sign-in works locally; follow-ups below)
- [ ] Remove `NEXT_PUBLIC_DEV_TOKEN` once the mock isn't used for signed-in flows
- [ ] Clerk-mode test without the network: override JwtBearer with a static OpenID configuration and an RSA key to cover issuer, JWKS and `azp`
- [ ] Check Clerk's pending-session status (`sts` claim) once real tokens are available; reject pending sessions if present
- [ ] Clerk mode: add My Orders / Cart links next to `<UserButton/>` (the dev menu has them)
- [ ] Clerk mode: show an error instead of a spinner on seller/orders pages if Clerk fails to load
- Done when: real Clerk sign-in works end to end (verified locally 2026-12-02; the deployed site is checked in Phase 7. Everything else is in place: only sellers reach seller endpoints, tested over HTTP as 401 signed out / 403 customer / 200 seller)

## Next

**Phase 6: Seller features** (done; real Cloudinary uploads deferred to Later)
- [ ] Seller product editing and removal (not in the spec yet; spec first)

**Phase 7: Deploy to Azure** (resources up; not deployed yet; see `docs/azure-deploy.md`)
- [x] One resource group; budget alert at $5 (2026-12-02)
- [x] Azure Database for PostgreSQL (B1ms, centralus), Container Apps environment and API app (placeholder image), Static Web App (Free), log workspace (2026-12-03)
- [x] Frontend as a static export for Static Web Apps; `/product?id=` route; `@clerk/react` (39278bf)
- [x] Production CORS origins only (localhost moved to Development settings) (39278bf)
- [x] Deploy workflow written: test → image to GHCR → migrations → Container App → frontend (39278bf; never run)
- [x] GitHub deploy identity: Entra app `quickcart-github-deploy`, federated credential for `main`, Contributor on `quickcart-rg` only (2026-12-03)
- [x] GitHub repo variables (6) and secret `AZURE_STATIC_WEB_APPS_API_TOKEN` set (2026-12-03)
- [ ] Merge `working` into `main` and push (first deploy)
- [ ] Make the GHCR package `quickcart-api` public, then re-run the workflow if the first run failed to pull the image
- [ ] Check the live site end to end: catalog, Clerk sign-in, cart, checkout, seller dashboard; the static export and `@clerk/react` haven't been run in a browser yet
- [ ] API connects as a least-privilege database role instead of the server admin
- [ ] Forwarded headers in the API (only needed if something starts depending on scheme or client IP)
- [ ] Host seed images ourselves (they hotlink a third-party GitHub repo)
- [ ] Upgrade the free trial to pay-as-you-go (decided 2026-12-03; user does it in the portal: Subscriptions → Azure subscription 1 → Upgrade). Deadline: 30 days after sign-up or when the $200 credit runs out, at the latest around 2027-01-01 (signed in by 2026-12-02; check the exact date in the portal). Without it the subscription is disabled and the site goes offline
  - [ ] After the upgrade: confirm the subscription is no longer `FreeTrial` and the spending limit is off; check `quickcart-rg` and the live site still run; record it in `docs/decisions.md`. From then on the $5 budget emails are the only cost warning (they don't stop spending)
- [ ] Check actual cost in Azure Cost Management a day after the first deploy
- Done when: the live site works end to end and a push to main deploys

## Later

- [ ] Set up Cloudinary (`docs/cloudinary-setup.md`) locally and on the deployed API, and add a product with a real image upload; then remove `NEXT_PUBLIC_FAKE_UPLOADS` (deferred 2026-12-03). Until then, adding a product with an image should fail on the live site: the deployed API has no Cloudinary settings, so its upload signature answers 503 (from the code; not tried live)
- [ ] Phase 8: Java (Spring Boot) backend implementing the same spec and schema; frontend works unchanged against it
- [ ] Optional UI toggle to switch between the .NET and Java APIs
- [ ] Note the end date of Azure's 12-month free Postgres offer; then keep paying, move to Supabase/Neon, or mock the DB
- [ ] Migrate `npm run lint` from deprecated `next lint` to the ESLint CLI (needed before Next 16)

- [ ] `GET /api/orders/{id}` for an order-detail view (spec first)
- [ ] Promo codes: the checkout UI has a promo box with no API support; out of scope for now

- [ ] Commit an end-to-end smoke test (Playwright) against the mock and the real API, so the Phase 2–3 checks can be re-run
- [ ] CI (GitHub Actions): spec lint, frontend lint/build, `dotnet test`, `dotnet ef migrations has-pending-model-changes`, Docker image build (first build of the committed Dockerfile outside the sandbox)
- [ ] Contract tests in CI: run Prism proxy against the .NET API to catch spec drift automatically
- [ ] Empty states for My Orders and seller orders
- [ ] Remove the dummy data from `frontend/assets/assets.js` once the backend has its own seed data

- [ ] Paginate list endpoints (orders, seller orders, products): lists are unbounded (spec change first)
- [ ] Show field-level validation messages in the frontend (toasts are generic today)
- [ ] Minor spec gaps from the Phase 5 review: 415 for non-JSON bodies isn't in the spec; length limits count UTF-16 units (emoji count double); JSON-parse errors add keys like `$.quantity`
- [ ] Tighten Cloudinary uploads: a signed upload preset or allowed formats and size limits, and a per-seller rate limit on signatures (a signature is reusable for about an hour and doesn't limit file type)
- [ ] Product names: trim before checking the length (200 characters plus trailing spaces is rejected today)
- [ ] Seller orders show the whole order (customer address, other sellers' items) per the spec; revisit for privacy if there are real multiple sellers
- [ ] User deletion: products block deleting their seller (`ON DELETE RESTRICT`); decide what happens when Clerk deletes a user

## Done recently
- [x] Page title is "TechMart" (the UI's store name) instead of "QuickCart - GreatStack" (2026-12-03)
- [x] .NET 10 SDK 10.0.404 installed on this Mac; `backend-dotnet/global.json` pins it for local builds and CI; tests pass on .NET 10 (2026-12-03)
- [x] Phase 4: Clerk application and session token set up; real sign-in, user creation and seller role verified locally against the .NET API (2026-12-02)
- [x] Stop tracking `.env`; add `.env.example`; ignore `.env*` in `.gitignore` (2026-11-30)
- [x] Add root `CLAUDE.md`, `.claude/settings.json` allow rules, `.claude/push-branches` (2026-11-30)
- [x] Phase 0: fixed lint (Next 15.5.29), removed template leftovers, moved app to `frontend/` with `api-spec/` and `backend-dotnet/` placeholders (2026-11-30)
- [x] Phase 1: `api-spec/openapi.yaml` with Redocly lint and Prism mock server, plus verifier fixes (2026-11-30)
- [x] Phase 2: frontend reads and writes everything through `lib/api.js`; verified end to end against the mock (2026-11-30)
- [x] Phase 2 verifier fixes: cart quantity box, serialized cart updates, product page by id, cent-accurate totals, unavailable cart items, clean errors (2026-11-30)
- [x] Phase 3: .NET 10 Web API with products and health endpoints, EF Core + Postgres, seed data, 11 integration tests, Dockerfile and Compose; frontend verified against it (2026-11-30)
- [x] Phase 3 verifier follow-ups: strict `category` (empty/repeated → 400), spec-value test for every product, test teardown order, Npgsql GSS log noise (2026-11-30)
- [x] Phase 4 pre-wiring: JWT auth (Clerk or dev tokens), `/api/me` with user creation, Seller policy, dev sign-in menu, sign-in guards on cart/checkout/orders/seller area (2026-11-30)
- [x] Phase 4 review follow-ups: ignore stale account/cart responses after a user switch, clear message on a rejected session, claim-length limits, startup checks (dev key length, `azp` required with Clerk outside Development), Compose bound to localhost (2026-11-30)
- [x] Phase 5: cart, addresses and orders on the .NET API (server totals, one transaction per checkout), 75 tests; customer journey verified end to end against it (2026-12-01)
- [x] Root README (architecture, how to run) and a real `frontend/README.md` (2026-12-01)
- [x] Phase 6: seller products, seller orders and Cloudinary upload signatures on the .NET API (Seller policy, spec-exact validation, DB checks), 100 tests; seller journey verified end to end with fake uploads (2026-12-01)
- [x] Phase 5 review fixes: cart changes serialized with checkout (per-user lock), cross-user scoping tests, NUL/overflow 400s, camelCase validation keys, DB-precision timestamps, cart refetch after a failed order; status evidence rows corrected (2026-12-01)
- [x] Phase 6 review fixes: image URLs limited to 2000 characters and to the store's own Cloudinary uploads (canonical https, no ports/credentials/whitespace); seller operations contract-checked through Prism (2026-12-01)
