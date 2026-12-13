# Architecture documentation

- [Architecture overview](architecture.md): goals, domain model, main flows and known limits

## C4 model

| Level | Document |
|---|---|
| 1. System context | [System context](c4/1-system-context.md) |
| 2. Containers | [Containers](c4/2-containers.md) |
| 3. Components | [API components](c4/3-components-api.md) |
| 3. Components | [Web application components](c4/3-components-web.md) |

## Architecture decision records

| ADR | Decision |
|---|---|
| [0001](adr/0001-clean-architecture.md) | Use Clean Architecture |
| [0002](adr/0002-tactical-domain-driven-design.md) | Model the domain with tactical DDD |
| [0003](adr/0003-use-case-classes-without-mediator.md) | One class per use case, without a mediator library |
| [0004](adr/0004-aggregate-repositories-and-unit-of-work.md) | Repositories per aggregate and a unit of work |
| [0005](adr/0005-result-pattern-and-problem-details.md) | Return results for expected failures and expose Problem Details |
| [0006](adr/0006-postgresql-with-ef-core.md) | PostgreSQL with Entity Framework Core |
| [0007](adr/0007-soft-delete-with-filtered-unique-indexes.md) | Soft delete with filtered unique indexes |
| [0008](adr/0008-jwt-in-http-only-cookie.md) | JWT in an HttpOnly cookie |
| [0009](adr/0009-documents-in-blob-storage.md) | Documents in Blob Storage with short-lived links |
| [0010](adr/0010-audit-trail.md) | Audit trail in the database and in logs |
| [0011](adr/0011-react-spa-with-service-layer.md) | React single-page application with a service layer |
| [0012](adr/0012-same-origin-through-reverse-proxy.md) | Serve the front end and the API from one origin |
| [0013](adr/0013-docker-compose-for-local-environment.md) | Docker Compose for the local environment |
| [0014](adr/0014-testing-strategy.md) | Testing strategy |
| [0015](adr/0015-optimistic-concurrency.md) | Optimistic concurrency for clients |
| [0016](adr/0016-client-search-with-post.md) | Client search with POST |
