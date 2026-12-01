# TODO

Each phase is done only when its "done when" check has been run and verified.

## Now

**Phase 4: Auth with Clerk** (pre-wired; needs Clerk keys)
- [ ] Create the Clerk application and session token template (`docs/clerk-setup.md`), set the keys, and sign in for real
- [ ] Remove `NEXT_PUBLIC_DEV_TOKEN` once the mock isn't used for signed-in flows
- [ ] Clerk-mode test without the network: override JwtBearer with a static OpenID configuration and an RSA key to cover issuer, JWKS and `azp`
- [ ] Check Clerk's pending-session status (`sts` claim) once real tokens are available; reject pending sessions if present
- [ ] Clerk mode: add My Orders / Cart links next to `<UserButton/>` (the dev menu has them)
- [ ] Clerk mode: show an error instead of a spinner on seller/orders pages if Clerk fails to load
- Done when: real Clerk sign-in works end to end and only sellers reach seller endpoints (policy is in place and tested; the endpoints arrive in Phase 6)

## Next

**Phase 6: Seller features**
- [ ] Signed Cloudinary uploads end to end (frontend side is in `lib/uploads.js`, untested against real Cloudinary); remove `NEXT_PUBLIC_FAKE_UPLOADS`
- [ ] Seller product list and seller orders
- [ ] Test isolation before the first test that creates products: product tests assume exactly the 10 seeded products (reset per test, e.g. Respawn, or a database per class). Cart, address and order tests are already isolated by using a new user each
- [ ] Before real product data exists: freeze `SeedData` (edits generate UpdateData/DeleteData migrations that would overwrite sellers' changes) or move demo data to a dev-only seeder
- [ ] Validate product input strictly (at most 2 decimals, offerPrice ≤ price, 1–4 images) and add matching database CHECK constraints
- Done when: a seller can add a product with images and it appears in the store

**Phase 7: Deploy to Azure**
- [ ] One resource group; budget alert at $5
- [ ] API on Azure Container Apps; Azure Database for PostgreSQL (smallest burstable tier)
- [ ] Frontend on Azure Static Web Apps (fall back to App Service if needed)
- [ ] Secrets in Container Apps secrets or Key Vault
- [ ] GitHub Actions: build → test → deploy
- [ ] API hardening for Azure: forwarded headers, production CORS origins only (drop the localhost default), connection string from Key Vault or managed identity
- [ ] Host seed images ourselves (they hotlink a third-party GitHub repo)
- Done when: the live site works end to end and a push to main deploys

## Later

- [ ] Phase 8: Java (Spring Boot) backend implementing the same spec and schema; frontend works unchanged against it
- [ ] Optional UI toggle to switch between the .NET and Java APIs
- [ ] Note the end date of Azure's 12-month free Postgres offer; then keep paying, move to Supabase/Neon, or mock the DB
- [ ] Migrate `npm run lint` from deprecated `next lint` to the ESLint CLI (needed before Next 16)
- [ ] Change page title from "QuickCart - GreatStack" template text

- [ ] `GET /api/orders/{id}` for an order-detail view (spec first)
- [ ] Promo codes: the checkout UI has a promo box with no API support; out of scope for now

- [ ] Commit an end-to-end smoke test (Playwright) against the mock and the real API, so the Phase 2–3 checks can be re-run
- [ ] CI (GitHub Actions): spec lint, frontend lint/build, `dotnet test`, `dotnet ef migrations has-pending-model-changes`, Docker image build (first build of the committed Dockerfile outside the sandbox)
- [ ] Contract tests in CI: run Prism proxy against the .NET API to catch spec drift automatically
- [ ] Empty states for My Orders and seller orders
- [ ] Remove the dummy data from `frontend/assets/assets.js` once the backend has its own seed data

## Done recently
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
