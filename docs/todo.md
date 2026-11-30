# TODO

Each phase is done only when its "done when" check has been run and verified.

## Now

**Phase 2: Connect the frontend to the API**
- [ ] Add `lib/api.js` (base URL from `NEXT_PUBLIC_API_URL`, added to `.env.example`; attaches auth token, a placeholder until Phase 4)
- [ ] Replace all six dummy-data loads with API calls
- [ ] Update field names to the spec: `_id` → `id`, `image` → `images`, `pincode` → `postalCode`, `date` → `createdAt`, order items flattened (`item.product.name` → `item.name`, plus `item.image`), order `status` values
- [ ] User: `isSeller` from `GET /api/me` instead of hardcoded `true`; drop `userData.cartItems`
- [ ] Orders pages: show `paymentMethod` / `paymentStatus` from the API instead of hardcoded "COD" / "Pending"
- [ ] Wire up forms: add address, place order, add product (convert price strings to numbers)
- [ ] Cart: read and update through the cart endpoints instead of React-only state; don't crash when a cart item's product is missing from the product list
- [ ] Decide what signed-out users get when adding to cart (cart endpoints need sign-in): redirect to sign-in, or a local cart merged at sign-in
- Done when: every page works against the mock API, with no dummy-data imports left

## Next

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

- [ ] `GET /api/orders/{id}` for an order-detail view (spec first)
- [ ] Promo codes: the checkout UI has a promo box with no API support; out of scope for now

## Done recently
- [x] Stop tracking `.env`; add `.env.example`; ignore `.env*` in `.gitignore` (2026-11-30)
- [x] Add root `CLAUDE.md`, `.claude/settings.json` allow rules, `.claude/push-branches` (2026-11-30)
- [x] Phase 0: fixed lint (Next 15.5.29), removed template leftovers, moved app to `frontend/` with `api-spec/` and `backend-dotnet/` placeholders (2026-11-30)
- [x] Phase 1: `api-spec/openapi.yaml` with Redocly lint and Prism mock server, plus verifier fixes (2026-11-30)
