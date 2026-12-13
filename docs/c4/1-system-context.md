# C4 level 1: System context

Who uses the system and what it depends on.

```mermaid
flowchart TB
    user["<b>User</b><br/>[Person]<br/>Manages clients and their documents"]
    admin["<b>Administrator</b><br/>[Person]<br/>Also deletes clients and reviews the audit trail"]
    system["<b>Mini CRM</b><br/>[Software system]<br/>Keeps the client registry, documents and audit trail"]

    user -->|"Uses, in a web browser"| system
    admin -->|"Uses, in a web browser"| system

    classDef person fill:#08427b,stroke:#052e56,color:#fff
    classDef internal fill:#1168bd,stroke:#0b4884,color:#fff
    class user,admin person
    class system internal
```

The system has no integration with external software systems. It does not send e-mail or call third-party APIs.
