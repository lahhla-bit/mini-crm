# ADR 0016: Client search with POST

- Status: Accepted

## Context

Users search clients by name, e-mail or tax ID. In a query string, these personal data are written to the access logs of every proxy between the browser and the API.

## Decision

The search is `POST /api/clients/search`, with the text, the status and the page in the body. Identifiers stay in URLs, because they are random, carry no personal data and grant no access without a valid session. Queries without personal data, such as the audit list, remain `GET`.

## Alternatives considered

- `GET` with a query string: the usual REST choice, but exposes the search text in logs.
- Removing query strings from the logs: depends on the configuration of every proxy and is easy to miss.
- The HTTP `QUERY` method: describes the intent better, but is not widely supported by tools and proxies.

## Consequences

- The search text does not reach access logs.
- The method does not show that the operation only reads data, so the API reference states it.
- HTTP caches cannot store the results. The API already disables HTTP caching, and the web application caches results in memory.
