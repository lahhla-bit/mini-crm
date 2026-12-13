# ADR 0005: Return results for expected failures and expose Problem Details

- Status: Accepted

## Context

"Not found" and "duplicate e-mail" are expected outcomes, and clients of the API need a stable way to identify them.

## Decision

Use cases return `Result` values for expected failures. Exceptions are kept for domain rule violations and unexpected errors. The API answers every failure as Problem Details with a stable `code`.

## Alternatives considered

- Exceptions for all failures: control flow becomes hidden.
- A custom error envelope: not a standard format.

## Consequences

- The front end maps `code` to the message it shows.
- Controllers must convert each failed result into a response.
