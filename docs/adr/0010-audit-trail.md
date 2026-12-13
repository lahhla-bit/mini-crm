# ADR 0010: Audit trail in the database and in logs

- Status: Accepted

## Context

It must be possible to know who did what and when.

## Decision

Use cases record an `AuditEntry` for sign-ins, sign-outs, client changes, uploads, download requests and deletions. After a successful save, each entry is also written to the structured log. Only administrators can read the trail.

## Alternatives considered

- Logs only: hard to query from the application.
- Automatic change tracking: captures data changes, but not actions such as a download request.

## Consequences

- New sensitive operations must record their entry explicitly.
- The trail is not tamper-proof against someone with direct database access.
