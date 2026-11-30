# TODO

Each phase is done only when its "done when" check has been run and verified.

## Now

**Phase 1: API contract**
- [ ] Write `api-spec/openapi.yaml` from the dummy data shapes: products, cart, addresses, orders, `/me`, seller endpoints
- [ ] Add a mock server that serves the spec
- Done when: the spec validates and the mock server answers every endpoint

## Next

**Phase 2: Connect the frontend to the API**
- [ ] Add `lib/api.js` (base URL from env var, attaches auth token)
- [ ] Replace all six dummy-data loads with API calls
- [ ] Wire up forms: add address, place order, add product
- Done when: every page works against the mock API, with no dummy-data imports left

**Phase 3: .NET backend foundation**
- [ ] ASP.NET Core Web API (controllers → services → EF Core) plus test project
- [ ] Dockerfile; Docker Compose with Postgres
- [ ] Products endpoints, EF Core migrations, seed data from the dummy data
- Done when: `dotnet test` passes and the frontend shows products from the real API

**Phase 4: Auth with Clerk**
- [ ] Frontend: Clerk sign-in; token attached to API calls
- [ ] Backend: JWT validation via Clerk's public keys, local user created on first request, seller policy from Clerk metadata, `GET /me`
- Done when: tests show signed-out users are blocked from protected endpoints and only sellers reach seller endpoints

**Phase 5: Customer features**
- [ ] Server-side cart
- [ ] Addresses
- [ ] Orders with totals calculated on the server
- Done when: cart → address → order → My Orders works, with tests for each

**Phase 6: Seller features**
- [ ] Add product with signed Cloudinary uploads
- [ ] Seller product list and seller orders
- Done when: a seller can add a product with images and it appears in the store

**Phase 7: Deploy to Azure**
- [ ] One resource group; budget alert at $5
- [ ] API on Azure Container Apps; Azure Database for PostgreSQL (smallest burstable tier)
- [ ] Frontend on Azure Static Web Apps (fall back to App Service if needed)
- [ ] Secrets in Container Apps secrets or Key Vault
- [ ] GitHub Actions: build → test → deploy
- Done when: the live site works end to end and a push to main deploys

## Later

- [ ] Phase 8: Java (Spring Boot) backend implementing the same spec and schema; frontend works unchanged against it
- [ ] Optional UI toggle to switch between the .NET and Java APIs
- [ ] Note the end date of Azure's 12-month free Postgres offer; then keep paying, move to Supabase/Neon, or mock the DB
- [ ] Replace boilerplate `frontend/README.md` and add a root project README
- [ ] Migrate `npm run lint` from deprecated `next lint` to the ESLint CLI (needed before Next 16)
- [ ] Change page title from "QuickCart - GreatStack" template text

## Done recently
- [x] Stop tracking `.env`; add `.env.example`; ignore `.env*` in `.gitignore` (2026-11-30)
- [x] Add root `CLAUDE.md`, `.claude/settings.json` allow rules, `.claude/push-branches` (2026-11-30)
- [x] Phase 0: fixed lint (Next 15.5.29), removed template leftovers, moved app to `frontend/` with `api-spec/` and `backend-dotnet/` placeholders (2026-11-30)
