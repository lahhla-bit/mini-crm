# ADR 0013: Docker Compose for the local environment

- Status: Accepted

## Context

It should be possible to run the system without installing a database or a storage service.

## Decision

Docker Compose starts PostgreSQL, Azurite, the API and nginx with the built front end. Images are built in multiple stages, so no SDK is needed on the host.

## Alternatives considered

- Manual installation: slow and error-prone.
- .NET Aspire: convenient for .NET developers, but requires the SDK on the host.

## Consequences

- Only Docker is required to run the system.
- The configuration is for local use and must not be used in production.
