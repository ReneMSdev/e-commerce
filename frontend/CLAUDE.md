# Frontend

Next.js 15 (App Router), React 19, Tailwind CSS 3, JavaScript (no TypeScript).
Imports use the `@/` alias for this folder (`jsconfig.json`).

## Commands (run in `frontend/`)

| Purpose | Command |
|---|---|
| Install | `npm ci` |
| Run locally | `npm run dev` (Turbopack, http://localhost:3000) |
| Build | `npm run build` |
| Lint | `npm run lint` |

## Structure

- `app/`: pages; `app/seller/` is the seller dashboard with its own layout
- `components/`: shared UI; `components/seller/` for the dashboard
- `context/AppContext.jsx`: global state (products, user, cart, `isSeller`)
- `assets/`: images, icons, and dummy data (`assets.js`)

## Conventions

- Data currently comes from dummy data in `assets/assets.js`. In Phase 2, all API calls go through one client module (`lib/api.js`) that reads the base URL from an env var; pages and components don't call `fetch` directly.
- Env vars: `NEXT_PUBLIC_*` values are exposed to the browser, so never put secrets in them.
