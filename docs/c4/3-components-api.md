# C4 level 3: API components

The main building blocks inside the API container.

```mermaid
flowchart TB
    spa["<b>Web application</b><br/>[Container]"]

    subgraph api["API"]
        subgraph presentation["Api project"]
            pipeline["<b>Request pipeline</b><br/>Forwarded headers, security headers, CORS,<br/>rate limiting, origin check, cookie JWT, exception handler"]
            controllers["<b>Controllers</b><br/>Auth, Clients, Documents, Dashboard, Audit"]
        end
        subgraph application["Application project"]
            usecases["<b>Use cases</b><br/>One class per operation"]
            validators["<b>Validators</b><br/>FluentValidation"]
            trail["<b>Audit trail</b><br/>Records who did what"]
            ports["<b>Ports</b><br/>Repositories, unit of work, identity,<br/>token issuer, document storage"]
        end
        subgraph domain["Domain project"]
            model["<b>Domain model</b><br/>Client, Document, AuditEntry and value objects"]
        end
        subgraph infrastructure["Infrastructure project"]
            persistence["<b>Persistence</b><br/>EF Core context, repositories, unit of work"]
            identity["<b>Identity</b><br/>ASP.NET Core Identity and JWT issuer"]
            storage["<b>Blob storage adapter</b><br/>Upload and SAS links"]
        end
    end

    db[("<b>Database</b>")]
    blob[("<b>Document storage</b>")]

    spa --> pipeline
    pipeline --> controllers
    controllers --> usecases
    usecases --> validators
    usecases --> trail
    usecases --> model
    usecases --> ports
    trail --> ports
    persistence -.->|implements| ports
    identity -.->|implements| ports
    storage -.->|implements| ports
    persistence --> db
    identity --> db
    storage --> blob

    classDef component fill:#85bbf0,stroke:#5d82a8,color:#000
    classDef external fill:#1168bd,stroke:#0b4884,color:#fff
    class pipeline,controllers,usecases,validators,trail,ports,model,persistence,identity,storage component
    class spa,db,blob external
```

## Use cases

| Area | Use cases |
|---|---|
| Authentication | `Login`, `Logout` |
| Clients | `CreateClient`, `UpdateClient`, `DeleteClient`, `GetClient`, `SearchClients` |
| Documents | `UploadDocument`, `ListDocuments`, `GetDocumentDownloadLink`, `DeleteDocument` |
| Reporting | `GetDashboardSummary`, `SearchAuditEntries` |

In the development environment, the Api project also serves an OpenAPI document and an interactive reference with Scalar.

The Api project references Infrastructure only to register services and to use role names, claim names and startup tasks.
