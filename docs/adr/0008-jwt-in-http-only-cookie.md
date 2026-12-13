# ADR 0008: JWT in an HttpOnly cookie

- Status: Accepted

## Context

The browser application needs authentication that scripts cannot read, and sign-out must really end the session. Browsers send cookies automatically, so other sites, including subdomains of the same domain, must not be able to use the session.

## Decision

Issue a JWT valid for 30 minutes in an `HttpOnly`, `Secure`, `SameSite=Strict` cookie. The token carries the Identity security stamp, which is compared with the database on every request and rotated on sign-out.

The cookie is named `__Host-minicrm.auth`. With this prefix, browsers only accept it over HTTPS, for the whole host and without a `Domain` attribute, so a subdomain cannot replace it.

The API also answers `403 Forbidden`, with the code `request.origin.forbidden`, to every request that can change data and has an `Origin` header different from its own address and from `Cors:AllowedOrigin`. Requests without `Origin` are accepted, because browsers always send it in these cases and other clients are not exposed to this attack.

The local environment runs on HTTP, so it disables `Secure` and uses the name without the prefix.

## Alternatives considered

- Tokens in `localStorage`: readable by any injected script.
- Server-side sessions: need a shared session store.
- `SameSite=Strict` alone: does not stop requests from another subdomain of the same site.
- Anti-forgery tokens: equally effective, but need an extra token in every request of the application.
- Refresh tokens: better user experience, but more surface for this scope.

## Consequences

- The user signs in again after 30 minutes.
- Sign-out ends all sessions of that user.
- Each request costs a user lookup.
- Proxies must forward the original `Host`, including the port, and the original scheme. Otherwise `Cors:AllowedOrigin` must contain the public address of the application.
- The front end and the API must share an origin, see [ADR 0012](0012-same-origin-through-reverse-proxy.md).
