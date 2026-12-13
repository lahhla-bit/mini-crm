# Mini CRM

A small CRM to manage clients and their documents, built with .NET 10 and React 19.

![Client list](docs/images/clients.png)

<details>
<summary>More screens</summary>

![Client documents](docs/images/documents.png)

![Dashboard in the dark theme](docs/images/dashboard-dark.png)

</details>

## Features

- Sign-in with two roles, `Admin` and `User`
- Client registry with search, pagination and duplicate detection
- CPF and CNPJ validation, including the alphanumeric CNPJ format
- Input masks for e-mail and phone, with Brazilian and American phone formats
- Protection against simultaneous edits of the same client
- Client documents with upload, short-lived download links and soft delete
- Audit trail for sign-ins and changes
- Dashboard summary
- Light, dark and system themes

## Tech stack

### Back end

| Area | Technology |
|---|---|
| Language | C# |
| Runtime and framework | .NET 10, ASP.NET Core Web API with controllers |
| Data access | Entity Framework Core 10, Npgsql |
| Database | PostgreSQL 17 |
| Authentication | ASP.NET Core Identity, JWT in an HttpOnly cookie |
| Validation | FluentValidation 12 |
| Logging | Serilog |
| API reference | Microsoft.AspNetCore.OpenApi, Scalar |
| File storage | Azure.Storage.Blobs SDK |
| Tests | xUnit, NSubstitute, WebApplicationFactory, Testcontainers |

### Front end

| Area | Technology |
|---|---|
| Languages | TypeScript 6, HTML, CSS |
| Library | React 19 |
| Build tool | Vite 8 |
| Routing | React Router 8 |
| Server state | TanStack Query 5 |
| Forms and validation | React Hook Form 7, Zod 4 |
| Styling | Tailwind CSS 4, Radix UI primitives, Lucide icons |
| Tests and linting | Vitest 5, Testing Library, ESLint 10 |

### Infrastructure

| Area | Technology |
|---|---|
| Containers | Docker, Docker Compose |
| Web server | nginx, serving the front end and proxying `/api` |
| Local storage emulator | Azurite |
| CI and dependency updates | GitHub Actions, Dependabot |

## Azure

The application runs entirely on your machine and needs no Azure subscription.

**Used in the code:** Azure Blob Storage through the official SDK. Documents go to a private container and are downloaded only through short-lived SAS links. Locally, Azurite emulates the service.

**Suggested production setup, not provisioned by this repository:**

| Need | Azure service |
|---|---|
| API | App Service or Container Apps |
| Front end | Static Web Apps with a linked back end, keeping `/api` on the same origin |
| Database | Azure Database for PostgreSQL Flexible Server |
| Documents | Blob Storage with soft delete and versioning |
| Secrets | Key Vault with managed identity |
| Logs and monitoring | Azure Monitor and Application Insights |

## Architecture

See the [architecture documentation](docs/README.md) for the C4 model and the decision records.

Clean Architecture with tactical DDD. Dependencies point inwards.

```
backend/src/Domain          aggregates, value objects and business rules
backend/src/Application     one class per use case, ports and validation
backend/src/Infrastructure  EF Core, Identity, JWT and Blob Storage
backend/src/Api             controllers, authentication and composition
frontend/src/models         types that mirror the API contracts
frontend/src/services       one class per resource, the only code that calls the API
frontend/src/features       screens and hooks
```

`Client` and `Document` are separate aggregates, so loading a client never loads its files.

In the front end the flow is component, hook, service and HTTP client. Components never know a URL.

## Requirements

### To run the application

Only Docker is required. The .NET SDK, Node.js, PostgreSQL and Azurite run inside containers.

- [Docker Desktop](https://www.docker.com/products/docker-desktop/), or Docker Engine with Compose v2
- On Windows, WSL 2 (`wsl --install` in an administrator terminal)
- Git, to clone the repository
- Free ports `3000`, `8080` and `10000`
- Internet access on the first build, to download images and packages

### To develop or run the tests

| Tool | Needed for |
|---|---|
| [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0) | Building and testing the back end |
| Docker, running | Back end integration tests |
| [Node.js 26](https://nodejs.org) with npm | Front end development server, lint and tests |

## Running locally

1. Start Docker Desktop and wait until the engine is running.
2. In the repository root, create the environment file and start the containers.

```bash
cp .env.example .env
docker compose up --build
```

3. Open `http://localhost:3000`.

| Account | Password variable in `.env` |
|---|---|
| `admin@example.com` | `SEED_ADMIN_PASSWORD` |
| `user@example.com` | `SEED_USER_PASSWORD` |

The first start creates the two accounts and 15 fictional clients.

| Address | Content |
|---|---|
| `http://localhost:3000` | Application |
| `http://localhost:8080/scalar` | Interactive API reference |
| `http://localhost:8080/openapi/v1.json` | OpenAPI document |

To stop, run `docker compose down`. Add `-v` to also delete the database and the stored files.

The values in `.env.example` are for local use only.

### Troubleshooting

- `docker` is not recognized: the terminal or editor was opened before Docker was installed. Close it completely and open it again.
- Cannot connect to the Docker API: start Docker Desktop and wait until the engine is running.
- A port is already in use: free ports `3000`, `8080` and `10000`, then run the command again.

## Front end development

With the containers running, start the Vite server and open `http://localhost:5173`. It proxies `/api` to the API.

```bash
cd frontend
npm ci
npm run dev
```

## Tests

Back end:

```bash
cd backend
dotnet test
```

Front end:

```bash
cd frontend
npm ci
npm run lint
npm test
```

The back end suite covers domain rules, use cases, the dependency rule and the HTTP API. The API tests start PostgreSQL and Azurite in disposable containers, so Docker must be running.

## Endpoints

The interactive reference, with every endpoint and model described, is at `http://localhost:8080/scalar`. To try the endpoints, run `POST /api/auth/login` first: the browser keeps the session cookie. The reference is only available in the development environment, which the local containers use.

| Method | Route | Access |
|---|---|---|
| POST | `/api/auth/login` | Anonymous |
| POST | `/api/auth/logout` | Signed in |
| GET | `/api/auth/me` | Signed in |
| POST | `/api/clients/search` | Signed in |
| POST | `/api/clients` | Signed in |
| GET, PUT | `/api/clients/{id}` | Signed in |
| DELETE | `/api/clients/{id}` | Admin |
| GET, POST | `/api/clients/{id}/documents` | Signed in |
| POST | `/api/clients/{id}/documents/{documentId}/download-link` | Signed in |
| DELETE | `/api/clients/{id}/documents/{documentId}` | Admin or uploader |
| GET | `/api/dashboard` | Signed in |
| GET | `/api/audit-entries` | Admin |

## Security and NIST alignment

The design follows controls from NIST SP 800-171 (Revision 2 numbering) and the NIST Cybersecurity Framework. It is a guideline for this project, not a certification or a compliance claim.

| Control family | How it is applied |
|---|---|
| 3.1 Access control | Individual accounts, `Admin` and `User` roles, authorization required by default on every endpoint, protected routes in the front end |
| 3.3 Audit and accountability | Sign-in, failed sign-in, sign-out, client changes, uploads, download requests and deletions are stored with user and time, and written to structured logs |
| 3.5 Identification and authentication | ASP.NET Core Identity password hashing, 12-character minimum, account lockout, similar response time for unknown accounts, 30-minute JWT in an `HttpOnly`, `SameSite=Strict` cookie with the `__Host-` prefix, sessions ended on sign-out |
| 3.8 Media protection | Private storage container, download links that expire in 5 minutes, soft delete |
| 3.13 System and communications protection | Personal data kept out of URLs and access logs, CORS restricted to one origin, writes from other origins rejected, security headers, rate limiting, HTTPS redirection and HSTS outside development |
| 3.14 System and information integrity | Server-side validation, file type checked by extension and content signature, build fails on vulnerable NuGet packages, `npm audit` in CI, Dependabot |

In CSF terms, these controls mostly cover the Protect and Detect functions.

### Known gaps

- No multi-factor authentication, which 800-171 requires (3.5.3)
- Local containers use plain HTTP; TLS 1.2 or later must be provided by the production platform
- Encryption at rest and blob versioning depend on the production storage and database settings
- No malware scanning for uploaded files
- Audit records are not protected against changes by a database administrator

## Trade-offs

- No mediator library: controllers receive the use case they need.
- No generic repository: each aggregate has the queries it uses.
- Single tenant and a single database, which is enough for this scope.

## Next steps

- Multi-factor authentication
- Secrets from a vault and TLS termination for production
- Malware scanning for uploaded files
