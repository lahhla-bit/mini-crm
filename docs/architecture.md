# Architecture overview

## Goals

| Goal | How it is addressed |
|---|---|
| Maintainability | Clean Architecture, one class per use case, typed service layer |
| Security | Controls aligned with NIST SP 800-171, described in the root README |
| Testability | Ports for external concerns, domain without dependencies |
| Easy local setup | One command starts the whole system |

## Domain model

```mermaid
erDiagram
    USER ||--o{ CLIENT : creates
    CLIENT ||--o{ DOCUMENT : has
    USER ||--o{ DOCUMENT : uploads
    USER |o--o{ AUDIT_ENTRY : generates

    CLIENT {
        uuid id
        string name
        string email
        string phone
        string phoneCountry
        string taxId
        string status
        int version
        datetime deletedAt
    }
    DOCUMENT {
        uuid id
        uuid clientId
        string fileName
        string contentType
        long sizeBytes
        string storageKey
        datetime deletedAt
    }
    AUDIT_ENTRY {
        uuid id
        datetime occurredAt
        string action
        string userEmail
        uuid entityId
    }
```

A failed sign-in produces an audit entry without a user identifier.

The client `version` prevents simultaneous edits from overwriting each other, see [ADR 0015](adr/0015-optimistic-concurrency.md).

## Sign-in

```mermaid
sequenceDiagram
    participant Browser
    participant API
    participant Database

    Browser->>API: POST /api/auth/login
    API->>Database: Check credentials and lockout
    API->>Database: Store audit entry
    API-->>Browser: User data and HttpOnly cookie
    Browser->>API: Next request with the cookie
    API->>Database: Compare the security stamp
    API-->>Browser: Response
```

## Document upload and download

```mermaid
sequenceDiagram
    participant Browser
    participant API
    participant Storage
    participant Database

    Browser->>API: POST file
    API->>API: Check size, extension and signature
    API->>Storage: Upload to a private container
    API->>Database: Store metadata and audit entry
    API-->>Browser: 201 Created

    Browser->>API: POST download-link
    API->>Database: Store audit entry
    API-->>Browser: Link valid for 5 minutes
    Browser->>Storage: GET with the link
    Storage-->>Browser: File
```

## Known limits

- Single tenant.
- Rate limit counters are kept in memory, so they are not shared between API instances.
- Every authenticated request reads the user from the database to validate the session.
- Text search does not use a dedicated index.
- A file can remain in storage without metadata if the database write fails after the upload.
- No multi-factor authentication and no malware scanning.
