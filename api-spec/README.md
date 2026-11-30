# API spec

`openapi.yaml` is the REST contract between the frontend and every backend
(.NET first, Java later). Backends implement it exactly; change the spec first,
then the code.

## Commands (run in `api-spec/`)

| Purpose | Command |
|---|---|
| Install tools | `npm ci` |
| Lint / validate | `npm run lint` (Redocly; fails if any example breaks its schema) |
| Mock server | `npm run mock` → http://localhost:4010 (Prism) |

The mock server returns the examples from the spec, validates request bodies
(400 on invalid input) and requires an `Authorization: Bearer <anything>`
header on protected endpoints (401 without one). It is static: writes don't
change what later reads return, and it can't return 403 (any token passes as a
seller).

## Lint configuration

- `redocly.yaml`: Redocly's recommended rules, minus the rule against
  localhost server URLs (the servers listed are for local development), with
  invalid examples raised from a warning to an error.
- `.redocly.lint-ignore.yaml`: the health check is exempt from "every
  operation needs a 4xx response"; it has none by design.
