# Clerk setup

Sign-in is pre-wired: until these steps are done, the app runs with
development sign-in (demo customer and seller). Nothing in the code changes
when you switch; only configuration does.

## 1. Create the application

1. Sign up at clerk.com (the free plan is enough) and create an application.
   Pick the sign-in methods you want (email, Google, ...).
2. From **API keys**, note the **publishable key** (`pk_test_...`), the
   **secret key** (`sk_test_...`) and the **Frontend API URL**
   (e.g. `https://your-app-12.clerk.accounts.dev`). The Frontend API URL is
   the token issuer the backend validates against.

## 2. Customize the session token

The API needs more than Clerk's default claims (see the `bearerAuth` scheme in
`api-spec/openapi.yaml`). In the dashboard, **Sessions → Customize session
token**, keep the name `__session` (the default session token, which the app
requests) and set the claims:

```json
{
  "name": "{{user.full_name}}",
  "email": "{{user.primary_email_address}}",
  "picture": "{{user.image_url}}",
  "role": "{{user.public_metadata.role}}"
}
```

Save, then sign out and back in: tokens issued before the change don't have
the new claims. Tokens without an email are rejected with 401, so every user
needs a primary email address.

## 3. Make someone a seller

In **Users**, open the user and set **Public metadata** to:

```json
{ "role": "seller" }
```

They see the Seller Dashboard after they sign out and back in.

## 4. Configure the apps

Frontend (`frontend/.env`):

```
NEXT_PUBLIC_CLERK_PUBLISHABLE_KEY=pk_test_...
```

When this is set, Clerk's sign-in replaces development sign-in
(`NEXT_PUBLIC_DEV_AUTH` is ignored). Rebuild after changing it. The secret key
isn't needed by the frontend: it only calls Clerk from the browser.

Backend (environment variables, or user secrets locally):

```
Auth__Authority=https://your-app-12.clerk.accounts.dev
Auth__AuthorizedParties__0=http://localhost:3000
```

With `Auth__Authority` set, development tokens are turned off and the
`/api/dev/token` endpoint returns 404. Outside Development the API refuses to
start without `Auth__AuthorizedParties` (the frontend origins), so a token
Clerk issued for another app isn't accepted. In Azure, put these in the
Container App's settings (Phase 7), with the deployed frontend's origin.

If the API rejects the Clerk session (usually because step 2 was skipped and
the token has no email), the app shows "The API didn't accept your sign-in".

## 5. Check it

1. Sign in through the Account button; the navbar shows your avatar.
2. `GET /api/me` returns your name and email; a `users` row appears.
3. Set the seller role (step 3), sign out and in: Seller Dashboard appears.
