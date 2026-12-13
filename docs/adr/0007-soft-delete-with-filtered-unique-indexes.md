# ADR 0007: Soft delete with filtered unique indexes

- Status: Accepted

## Context

Deleted records must remain available for audit, and the e-mail or tax ID of a deleted client must be reusable.

## Decision

Mark clients and documents with `DeletedAt` and hide them with query filters. Unique indexes on e-mail and tax ID only include rows that are not deleted. The use case checks duplicates first and the index covers concurrent requests.

## Alternatives considered

- Physical delete: loses history.
- Unique indexes over all rows: blocks reuse after deletion.

## Consequences

- Data and files accumulate, so a retention policy will be needed.
- Queries that must see deleted rows have to disable the filter explicitly.
