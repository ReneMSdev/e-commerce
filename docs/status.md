# Status

_Last verified: 2026-11-30 at 85805a1 + uncommitted verifier fixes_

Phases 0–2 are done: the frontend in `frontend/` now gets all its data from
the API defined in `api-spec/openapi.yaml`, tested end to end against the mock
server. There is no real backend yet. Next up: Phase 3, the .NET backend (see
`docs/todo.md`).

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

**State:** not started (`backend-dotnet/` holds a placeholder README). Planned:
ASP.NET Core Web API + PostgreSQL + Clerk auth, hosted on Azure (see
`docs/decisions.md`).
