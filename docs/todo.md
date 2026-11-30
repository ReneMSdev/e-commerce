# TODO

Each phase is done only when its "done when" check has been run and verified.

## Now

**Phase 4: Auth with Clerk**
- [ ] Frontend: Clerk sign-in; token attached to API calls via `setTokenProvider` in `lib/api.js`; remove `NEXT_PUBLIC_DEV_TOKEN`
- [ ] Decide what signed-out users get when adding to cart (cart endpoints need sign-in): redirect to sign-in, or a local cart merged at sign-in
- [ ] Backend: JWT validation via Clerk's public keys, local user created on first request, seller policy from Clerk metadata, `GET /me`
- [ ] Test isolation before the first test that writes data: reset the database per test (e.g. Respawn) or per class; current tests assume exactly the 10 seeded products
- Done when: tests show signed-out users are blocked from protected endpoints and only sellers reach seller endpoints

## Next

**Phase 5: Customer features**
- [ ] Server-side cart
- [ ] Addresses
- [ ] Orders with totals calculated on the server
- Done when: cart → address → order → My Orders works, with tests for each

**Phase 6: Seller features**
- [ ] Signed Cloudinary uploads end to end (frontend side is in `lib/uploads.js`, untested against real Cloudinary); remove `NEXT_PUBLIC_FAKE_UPLOADS`
- [ ] Seller product list and seller orders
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
- [ ] Replace boilerplate `frontend/README.md` and add a root project README
- [ ] Migrate `npm run lint` from deprecated `next lint` to the ESLint CLI (needed before Next 16)
- [ ] Change page title from "QuickCart - GreatStack" template text

- [ ] `GET /api/orders/{id}` for an order-detail view (spec first)
- [ ] Promo codes: the checkout UI has a promo box with no API support; out of scope for now

- [ ] Commit an end-to-end smoke test (Playwright) against the mock and the real API, so the Phase 2–3 checks can be re-run
- [ ] CI (GitHub Actions): spec lint, frontend lint/build, `dotnet test`, `dotnet ef migrations has-pending-model-changes`, Docker image build (first build of the committed Dockerfile outside the sandbox)
- [ ] Contract tests in CI: run Prism proxy against the .NET API to catch spec drift automatically
- [ ] Seller pages: redirect non-sellers instead of showing the API's 403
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
