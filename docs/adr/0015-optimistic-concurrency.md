# ADR 0015: Optimistic concurrency for clients

- Status: Accepted

## Context

Two users can edit the same client at the same time, and the last one to save must not silently discard the changes of the other.

## Decision

`Client` has a `Version` that increases on every change. The API returns it and requires it on update. An outdated version is answered with `409 Conflict` and the code `record.changed`. The version is also an EF Core concurrency token, which covers requests that pass the check at the same moment.

## Alternatives considered

- Last write wins: simple, but loses data without warning.
- Pessimistic locks: block other users and need expiration rules.
- The PostgreSQL `xmin` column: needs no extra column, but ties the contract to the database.

## Consequences

- The user must open the client again after a conflict and repeat the change.
- Clients of the API must send back the version they read.
