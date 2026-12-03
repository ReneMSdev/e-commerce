# Azure deployment

Everything runs in resource group `quickcart-rg` (subscription "Azure subscription 1",
a free trial). Resources are in **centralus**: the trial blocks new Postgres servers in
eastus, eastus2, westus2 and southcentralus, and the API stays next to its database.
The resource group itself is in eastus (it only holds metadata).

| Piece | Resource | Notes |
|---|---|---|
| Database | `quickcart-db-e41fb4` (PostgreSQL 17 Flexible Server, Burstable B1ms, 32 GB) | No HA, no geo-backup, autogrow off. TLS required. Firewall allows Azure services only. Database `quickcart`. Admin `quickcartadmin`; password in the macOS Keychain under `quickcart-azure-pg:quickcart-db-e41fb4` and in the Container App secret `db-connection` |
| API | Container App `quickcart-api` in environment `quickcart-env` | https://quickcart-api.proudmoss-be5d1344.centralus.azurecontainerapps.io. Scales 0–1, 0.25 CPU / 0.5 GB, port 8080. Image from `ghcr.io/renemsdev/quickcart-api` |
| Frontend | Static Web App `quickcart-web` (Free) | **https://techmart.renemsdev.com** (custom domain; Azure-managed HTTPS certificate), also https://purple-tree-09495f310.8.azurestaticapps.net. Static export of `frontend/` |
| Logs | Log Analytics workspace `quickcart-logs` | 30-day retention |
| Budget | `quickcart-monthly-5usd` on the subscription | Emails at 80% and 100% actual, 100% forecast |

## API settings (Container App environment variables)

| Variable | Value |
|---|---|
| `ASPNETCORE_ENVIRONMENT` | `Production` |
| `ConnectionStrings__Default` | secret `db-connection` (`SSL Mode=Require`) |
| `Auth__Authority` | `https://welcomed-heron-165.clerk.accounts.dev` (Clerk development instance) |
| `Auth__AuthorizedParties__0`, `Cors__AllowedOrigins__0` | `https://purple-tree-09495f310.8.azurestaticapps.net` |
| `Auth__AuthorizedParties__1`, `Cors__AllowedOrigins__1` | `https://techmart.renemsdev.com` |

These variables live only in the Container App (the deploy workflow changes only the image).
To change them: `az containerapp update -g quickcart-rg -n quickcart-api --set-env-vars NAME=value`.

## Custom domain

`techmart.renemsdev.com`: a CNAME at Porkbun (DNS for `renemsdev.com`) pointing to
`purple-tree-09495f310.8.azurestaticapps.net`, added to the Static Web App with
`az staticwebapp hostname set ... --validation-method cname-delegation` (status Ready
2026-12-03). The domain has a catch-all `*` CNAME to Porkbun's parking page; the
specific `techmart` record overrides it. Any new site origin must also be added to the
API's `Cors__AllowedOrigins__N` and `Auth__AuthorizedParties__N`.

Cloudinary isn't configured on the deployed API yet (see `docs/cloudinary-setup.md`).

## Deploys

`.github/workflows/deploy.yml` runs on every push to `main` (or by hand):

1. API tests and a pending-migration check.
2. API image pushed to GitHub Container Registry, tagged with the commit SHA.
3. Database migrations: an EF Core migration bundle runs from the runner, whose IP is
   allowed through the Postgres firewall for that step only.
4. The Container App switches to the new image; a request to `/api/products` checks it.
5. Frontend lint and static build, then upload to the Static Web App.

GitHub settings the workflow reads:

| Kind | Name | Value |
|---|---|---|
| Variable | `AZURE_CLIENT_ID` | app ID of the Entra app `quickcart-github-deploy` |
| Variable | `AZURE_TENANT_ID`, `AZURE_SUBSCRIPTION_ID` | from `az account show` |
| Variable | `POSTGRES_SERVER` | `quickcart-db-e41fb4` |
| Variable | `API_URL` | the Container App URL above |
| Variable | `CLERK_PUBLISHABLE_KEY` | the Clerk publishable key (public by design) |
| Secret | `AZURE_STATIC_WEB_APPS_API_TOKEN` | `az staticwebapp secrets list -n quickcart-web --query properties.apiKey -o tsv` |

The Entra app signs in with OIDC (a federated credential for
`repo:ReneMSdev/e-commerce:ref:refs/heads/main`), so no Azure password is stored in
GitHub. It has Contributor on `quickcart-rg` only.

The GHCR package `quickcart-api` must be **public** so the Container App can pull it
without registry credentials (GitHub → Packages → quickcart-api → Package settings →
Change visibility). New packages start private.

## Costs to watch

- The free trial ends 30 days after sign-up; upgrade to pay-as-you-go before then or
  the resources are switched off.
- Postgres B1ms is covered by the 12-month free offer, then roughly $15–20/month
  (estimate, not checked against the live price list).
- To pause spending: `az postgres flexible-server stop -g quickcart-rg -n quickcart-db-e41fb4`
  (Azure restarts a stopped server after 7 days).
