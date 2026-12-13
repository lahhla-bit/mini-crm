# C4 level 3: Web application components

The main building blocks inside the browser application.

```mermaid
flowchart TB
    user["<b>User or administrator</b><br/>[Person]"]

    subgraph spa["Web application"]
        router["<b>Router and guards</b><br/>Public, signed-in and admin routes"]
        layout["<b>Layout and UI kit</b><br/>Sidebar, header, dialogs, form controls"]
        theme["<b>Theme provider</b><br/>Light, dark and system"]
        features["<b>Feature screens</b><br/>Auth, dashboard, clients, documents, audit"]
        hooks["<b>Hooks</b><br/>TanStack Query: cache and loading state"]
        services["<b>Services</b><br/>One class per API resource"]
        http["<b>HTTP client</b><br/>fetch, cookies and error mapping"]
        models["<b>Models</b><br/>Types of the API contracts"]
    end

    api["<b>API</b><br/>[Container]"]

    user --> router
    router --> layout
    router --> features
    layout --> theme
    features --> layout
    features --> hooks
    hooks --> services
    services --> http
    services -.->|typed by| models
    http -->|"JSON, /api"| api

    classDef person fill:#08427b,stroke:#052e56,color:#fff
    classDef component fill:#85bbf0,stroke:#5d82a8,color:#000
    classDef external fill:#1168bd,stroke:#0b4884,color:#fff
    class user person
    class router,layout,theme,features,hooks,services,http,models component
    class api external
```

Some simple read screens, such as the dashboard and the audit list, declare their query in the page component instead of a separate hook file.
