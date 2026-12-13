# ADR 0014: Testing strategy

- Status: Accepted

## Context

The tests must give confidence in the behavior of the real database and storage, without manual setup.

## Decision

Use xUnit for domain rules, use cases with NSubstitute, dependency rules and HTTP integration tests with `WebApplicationFactory`. Integration tests start PostgreSQL and Azurite in disposable containers with Testcontainers and apply the real migrations. The front end uses Vitest for services, validation, masks and the client list.

## Alternatives considered

- In-memory SQLite and a fake storage: faster and without Docker, but hides behavior specific to PostgreSQL, such as rejected characters and offsets.

## Consequences

- Docker must be running to execute the integration tests.
- Migrations, unique indexes, concurrency and download links are tested against the real services.
