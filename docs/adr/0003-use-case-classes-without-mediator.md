# ADR 0003: One class per use case, without a mediator library

- Status: Accepted

## Context

Each operation should have a single responsibility and be easy to find.

## Decision

Write one class per use case with a `HandleAsync` method, registered in dependency injection and requested directly by the controller action.

## Alternatives considered

- A mediator library: adds indirection and a commercially licensed dependency in the case of MediatR.
- One service class per resource: it grows quickly and accumulates unrelated dependencies.

## Consequences

- Navigation from controller to logic is direct.
- There is no shared behavior pipeline, so cross-cutting steps such as validation are called explicitly.
