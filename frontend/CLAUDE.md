# Frontend

Next.js 15 (App Router), React 19, Tailwind CSS 3, JavaScript (no TypeScript).
Imports use the `@/` alias for this folder (`jsconfig.json`).

## Commands (run in `frontend/`)

| Purpose | Command |
|---|---|
| Install | `npm ci` |
| Run locally | `npm run dev` (Turbopack, http://localhost:3000) |
| Build | `npm run build` (static export to `out/`; `npm run start` doesn't work with it, serve `out/` with any static server) |
| Lint | `npm run lint` |

## Structure

- `app/`: pages; `app/seller/` is the seller dashboard with its own layout
- `components/`: shared UI; `components/seller/` for the dashboard
- `context/AppContext.jsx`: global state (products, user, cart, `isSeller`), loaded from the API
- `lib/api.js`: the API client, one function per operation in `api-spec/openapi.yaml`
- `lib/uploads.js`: direct browser-to-Cloudinary image upload; `lib/format.js`: display labels
- `assets/`: images and icons. `assets.js` still exports the old dummy data, kept only as seed material for the backend; nothing imports it.

## Conventions

- The site is a static export (`output: 'export'` in `next.config.mjs`) served by Azure Static Web Apps. Every page must render in the browser: no server components that fetch data, no server actions, no route handlers, no middleware, no dynamic path segments (use query strings, e.g. `/product?id=...`; read them with `useSearchParams` inside a `<Suspense>` boundary). `next/image` is unoptimized.
- Clerk comes from `@clerk/react`, not `@clerk/nextjs` (its provider needs server actions).
- Sign-in (`context/AuthContext.jsx`): Clerk when `NEXT_PUBLIC_CLERK_PUBLISHABLE_KEY` is set (see `docs/clerk-setup.md`); otherwise `NEXT_PUBLIC_DEV_AUTH=true` gives a development sign-in menu (demo customer or seller, tokens from the .NET API's `/api/dev/token`); otherwise a static `NEXT_PUBLIC_DEV_TOKEN` for the mock. Components read `auth` from `useAppContext()` (`isSignedIn`, `requestSignIn()`, ...). The cart, checkout, addresses and orders need sign-in; the seller area needs the seller role.
- All API calls go through `lib/api.js`; pages and components don't call `fetch` directly. Errors surface as `ApiError` (with the problem details) and are shown with `react-hot-toast`.
- Env vars (see `.env.example`): `NEXT_PUBLIC_API_URL` (defaults to the mock, http://localhost:4010); `NEXT_PUBLIC_DEV_TOKEN` and `NEXT_PUBLIC_FAKE_UPLOADS` are for mock testing only and go away with Clerk (Phase 4) and real uploads (Phase 6). `NEXT_PUBLIC_*` values are built into the browser bundle, so never put secrets in them, and rebuild after changing them.
- To run against the .NET API: start it (see `backend-dotnet/CLAUDE.md`), set `NEXT_PUBLIC_API_URL=http://localhost:5000` and `NEXT_PUBLIC_DEV_AUTH=true`, and run on port 3000 (the API's CORS allows only http://localhost:3000).
- To run against the mock: start `npm run mock` in `api-spec/`, then set `NEXT_PUBLIC_DEV_TOKEN=dev` and `NEXT_PUBLIC_FAKE_UPLOADS=true` in `.env` and run `npm run dev`.
