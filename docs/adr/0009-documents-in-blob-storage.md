# ADR 0009: Documents in Blob Storage with short-lived links

- Status: Accepted

## Context

Files must not live on the application server or be reachable through permanent addresses.

## Decision

Store files in a private Blob Storage container under generated keys. The API validates size, extension and content signature before uploading. Downloads use a read-only SAS link that expires in 5 minutes and forces an attachment.

## Alternatives considered

- Files in the database: increases database size and backup time.
- Streaming downloads through the API: keeps full control, but spends API resources on file transfer.

## Consequences

- Anyone holding a link can use it until it expires.
- The browser must reach the storage address.
- Upload and metadata are not atomic.
