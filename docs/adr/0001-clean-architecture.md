# ADR 0001: Use Clean Architecture

- Status: Accepted

## Context

The project must show clear separation of concerns and stay easy to change and test.

## Decision

Split the back end into four projects: Domain, Application, Infrastructure and Api. Dependencies point inwards. Application defines the ports and Infrastructure implements them. Architecture tests fail the build if Domain or Application gain a forbidden dependency.

## Alternatives considered

- A single project organized by folders: less ceremony, but nothing enforces the boundaries.
- Controller, handler and repository layers: simple, but business rules tend to depend on persistence details.

## Consequences

- Business rules can be tested without a database or a web server.
- A small change may touch several projects.
