# ADR 0004: Repositories per aggregate and a unit of work

- Status: Accepted

## Context

Use cases must not depend on Entity Framework Core, and a business change must be committed together with its audit entry.

## Decision

Define one repository interface per aggregate, exposing only the queries that exist, and one `IUnitOfWork` that saves all changes. A unique constraint violation is translated into an application exception.

## Alternatives considered

- A generic repository: it hides query capabilities and ends up leaking them again.
- Using the database context in use cases: couples Application to the ORM.

## Consequences

- Client and document changes are saved in one transaction with their audit entries.
- Writes made by ASP.NET Core Identity during sign-in and sign-out are saved separately.
