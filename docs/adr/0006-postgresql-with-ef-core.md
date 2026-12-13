# ADR 0006: PostgreSQL with Entity Framework Core

- Status: Accepted

## Context

The data is relational and needs uniqueness guarantees and transactions.

## Decision

Use PostgreSQL 17 with Entity Framework Core 10 and code-first migrations. Migrations are applied at startup only when `Database:ApplyMigrations` is enabled, as in the local environment.

## Alternatives considered

- SQL Server: equally suitable, with higher local resource use and licensing cost in production.
- A document database: weaker fit for relations and uniqueness.

## Consequences

- The schema is versioned with the code.
- Production deployments need a separate migration step.
