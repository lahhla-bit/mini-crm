# ADR 0011: React single-page application with a service layer

- Status: Accepted

## Context

API access should be readable by developers who work mostly with C#, and components should not know URLs.

## Decision

Build the front end with React, TypeScript and Vite. One class per resource in `services` performs the calls, typed with `models`. A single HTTP client handles cookies and errors. TanStack Query manages cache and loading state on top of the services.

## Alternatives considered

- Calling `fetch` inside components: spreads URLs and error handling.
- A generated client: avoids duplicated types, but adds a build step and less readable code.
- Server-side rendering: not needed for a signed-in application.

## Consequences

- The flow is component, hook, service, HTTP client.
- Models must be kept in sync with the API contracts by hand.
