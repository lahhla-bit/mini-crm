# ADR 0012: Serve the front end and the API from one origin

- Status: Accepted

## Context

A `SameSite=Strict` cookie requires the browser to see the application and the API as the same site.

## Decision

nginx serves the static files and proxies `/api` to the API. The Vite development server does the same. The API trusts forwarded headers only from the configured proxy network.

## Alternatives considered

- Separate origins with CORS: requires `SameSite=None` and extra protection against cross-site request forgery.

## Consequences

- No cross-origin requests in normal use. CORS stays restricted to one origin.
- Production hosting must keep the same arrangement.
- nginx forwards the original `Host`, which the API uses to check the origin of each request, see [ADR 0008](0008-jwt-in-http-only-cookie.md).
