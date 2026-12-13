# ADR 0002: Model the domain with tactical DDD

- Status: Accepted

## Context

Rules such as "a client needs an e-mail or a phone number" must hold no matter which use case changes the data.

## Decision

`Client` and `Document` are separate aggregates without public setters. `Email`, `PhoneNumber` and `TaxId` are value objects that cannot be created in an invalid state. `Document` references its client by identifier only.

## Alternatives considered

- Anemic entities with rules in services: less code, but rules can be bypassed.
- Documents inside the client aggregate: loading a client would load all its file metadata.

## Consequences

- Invalid objects cannot exist in memory.
- The persistence mapping needs owned types and private constructors.
- Input validation and domain rules overlap on purpose: the first gives field errors, the second protects the model.
