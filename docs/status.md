# Status

_Last verified: 2026-11-30 at e655483_

Frontend prototype (Next.js storefront and seller dashboard) running entirely on
dummy data; there is no backend yet. Next up: Phase 0 project setup (see
`docs/todo.md`), then the OpenAPI spec.

## Frontend

**State:** Next.js 15 (App Router), React 19, Tailwind 3. Customer pages (home,
all products, product detail, cart, add address, order placed, my orders) and a
seller dashboard (add product, product list, orders). All data comes from
`assets/assets.js` dummy data, loaded in `context/AppContext.jsx`,
`app/my-orders/page.jsx`, `app/seller/orders/page.jsx`,
`app/seller/product-list/page.jsx` and `components/OrderSummary.jsx`. The cart
is in React state only, and forms don't submit anywhere. `isSeller` is
hardcoded to `true`.

| Check | Result | Evidence |
|---|---|---|
| Build | passing | `npm run build`: compiled, 13 static pages generated (e655483, 2026-11-30) |
| Lint | failing | `npm run lint`: "Cannot serialize key "parse" in parser: Function values are not supported." (e655483, 2026-11-30) |
| Tests | none | No test setup exists yet |

**Known issues:**
- Lint is broken by an ESLint config error (likely `eslint.config.mjs` vs. Next 15.1 / ESLint 9 compatibility); not investigated.
- `.env` is tracked in git (the `.env*` line in `.gitignore` is commented out). All its secret values (Clerk, MongoDB, Inngest, Cloudinary) are empty, so nothing has leaked; it just shouldn't be tracked.
- `lib/authSeller.js` imports `@clerk/nextjs`, which isn't installed; nothing imports the file.
- `README.md` is the create-next-app boilerplate.

## Backend

**State:** not started. Planned: ASP.NET Core Web API + PostgreSQL + Clerk auth,
hosted on Azure (see `docs/decisions.md`).
