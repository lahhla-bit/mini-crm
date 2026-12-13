# C4 level 2: Containers

The deployable parts of the system and how they communicate. Here "container" has the C4 meaning; each one also runs as a Docker container locally.

```mermaid
flowchart TB
    user["<b>User or administrator</b><br/>[Person]"]

    subgraph system["Mini CRM"]
        web["<b>Web server</b><br/>[Container: nginx]<br/>Serves the application and proxies /api"]
        spa["<b>Web application</b><br/>[Container: React, TypeScript]<br/>Runs in the browser"]
        api["<b>API</b><br/>[Container: ASP.NET Core, .NET 10]<br/>Business rules, authentication and authorization"]
        db[("<b>Database</b><br/>[Container: PostgreSQL 17]<br/>Users, clients, document metadata, audit")]
        blob[("<b>Document storage</b><br/>[Container: Azure Blob Storage, Azurite locally]<br/>File contents")]
    end

    user -->|"Opens"| spa
    web -->|"Delivers static files"| spa
    spa -->|"JSON over HTTP, /api"| web
    web -->|"Proxies requests"| api
    api -->|"Reads and writes, Npgsql"| db
    api -->|"Uploads files and signs links"| blob
    spa -->|"Downloads with a temporary link"| blob

    classDef person fill:#08427b,stroke:#052e56,color:#fff
    classDef internal fill:#1168bd,stroke:#0b4884,color:#fff
    class user person
    class web,spa,api,db,blob internal
```

## Local ports

| Container | Address |
|---|---|
| Web server | `http://localhost:3000` |
| API | `http://localhost:8080`, with the API reference at `/scalar` |
| Document storage | `http://localhost:10000` |
| Database | Not published |

The local environment uses plain HTTP. In production, TLS must be terminated in front of the web server, the API and the storage.
