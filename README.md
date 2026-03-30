# Northwind Traders (internal tools)

## How to run your project locally

### Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/download) (solution targets `net10.0`)
- [Node.js](https://nodejs.org/) (Vite + React client when the client is not running in Docker)
- Docker + Docker Compose (optional). Docker Desktop is one option on macOS/Windows; any compatible Docker Engine + Compose is fine.

### SQL Server in Docker + local IDE (VS Code or Visual Studio)

Use this when SQL runs in a container (start it with **`docker compose up -d sql`**) and you start the API (and optional client) from an IDE—not the full `docker compose up` stack.

1. From the repo root, start only SQL Server and wait until it is healthy (Docker Desktop or CLI shows the container ready):

   ```bash
   docker compose up -d sql
   ```

2. **First IDE startup only:** set **`Northwind:ApplyInstnwndOnStartup`** to **`true`** in `NorthwindTraders.Api/appsettings.Development.json` (or in [.NET user secrets](https://learn.microsoft.com/aspnet/core/security/app-secrets) for that project). If you omit the key, the API defaults this flag to **`true`** (see `DatabaseBootstrap`) so the **Northwind** database and `Database/instnwnd.sql` can be applied when `dbo.Products` is missing.

3. Start the app from **VS Code** (e.g. **Cmd+Shift+B** / **Ctrl+Shift+B** using [`.vscode/tasks.json`](.vscode/tasks.json), or `dotnet run --project NorthwindTraders.Api` plus `npm run dev` in the client) or from **Visual Studio** (e.g. **StartApp** launch profile, **F5**).

4. **After the first successful run** (database and seed are in place): set **`Northwind:ApplyInstnwndOnStartup`** to **`false`** in `appsettings.Development.json` or user secrets. **Keep it `false` for every later StartApp / F5 / build-task run** so startup does not repeat catalog bootstrap. Set it back to **`true`** only if you intentionally reset SQL (e.g. removed the `sql-data` volume) and need to seed again.

`ConnectionStrings:Northwind` for the default compose SQL port is already aligned with `appsettings.Development.json` (`127.0.0.1`, port **1433**). If you change **`MSSQL_SA_PASSWORD`**, use the same password in that connection string.

### Docker full stack

From the repository root:

```bash
docker compose up --build
```

Open [http://localhost:8080](http://localhost:8080). Ports: client **8080**, API **5249**, SQL Server **1433**.

Optional SA password (must meet SQL Server complexity rules):

```bash
MSSQL_SA_PASSWORD='Your_strong_password123!' docker compose up --build
```

The API waits for SQL Server’s health check before starting. For the **first** run against an empty SQL instance, set **`Northwind:ApplyInstnwndOnStartup`** to **`true`** (or rely on the default when the setting is omitted — see `DatabaseBootstrap`) so the **Northwind** database is created and `Database/instnwnd.sql` is applied when `dbo.Products` is missing. **After** that initial startup succeeds, set it to **`false`** in `appsettings.Development.json` (or user secrets) for normal day-to-day work so startup does not re-run catalog bootstrap checks.

**Apple Silicon:** the SQL Server image is `linux/amd64`; Docker runs it under emulation (slower but consistent).

### Start on macOS

**Full stack** — same as [Docker full stack](#docker-full-stack) above (`docker compose up --build`, then [http://localhost:8080](http://localhost:8080)).

**SQL in Docker only, API + client on the machine** — follow [SQL Server in Docker + local IDE](#sql-server-in-docker--local-ide-vs-code-or-visual-studio). On macOS, typical flow: `docker compose up -d sql`, then **Cmd+Shift+B** in VS Code (see [`.vscode/tasks.json`](.vscode/tasks.json)), or manually `dotnet run --project NorthwindTraders.Api` and in `NorthwindTraders.Client` run `npm install && npm run dev` (dev UI: [http://localhost:3000](http://localhost:3000), Vite proxies `/api`).

### Start on Windows

**Full stack** — same as [Docker full stack](#docker-full-stack) above:

```powershell
docker compose up --build
```

Then open [http://localhost:8080](http://localhost:8080).

**SQL in Docker only + VS Code** — follow [SQL Server in Docker + local IDE](#sql-server-in-docker--local-ide-vs-code-or-visual-studio). Typical flow: `docker compose up -d sql`, then **Ctrl+Shift+B** (see [`.vscode/tasks.json`](.vscode/tasks.json)).

**SQL in Docker only + Visual Studio** — same steps (SQL with `docker compose up -d sql`, first run with **`ApplyInstnwndOnStartup`** **`true`**, then **`false`** on every later **StartApp** / **F5**): see [SQL Server in Docker + local IDE](#sql-server-in-docker--local-ide-vs-code-or-visual-studio). Open the solution, pick **StartApp**, **F5** after SQL is up.

### Tests

From the repository root:

```bash
dotnet test
```

Tests use an in-memory EF Core provider (`appsettings.Testing.json` sets `Database:Provider` to `InMemory`).

### Regenerating EF models (database-first)

If you change the live schema and want to refresh scaffolded entities:

Double-click **`scripts/scaffold-northwind.command`** in Finder, or run:

```bash
./scripts/scaffold-northwind.command
```

On Windows, double-click **`scripts\scaffold-northwind.bat`** or run it from Command Prompt. Requires a reachable SQL Server with **Northwind** already present. See script comments for the connection string override `NORTHWIND_CONNECTION_STRING`.

---

## Assumptions and trade-offs

### Implicit usings (`ImplicitUsings`)

The API and library projects enable **implicit usings** (`<ImplicitUsings>enable</ImplicitUsings>` in the `.csproj`). **Benefits:** common namespaces (`System`, `System.Linq`, etc.) are available without repetitive `using` lines, so files stay focused on domain code. **Trade-offs:** it is less obvious which file depends on which namespace; newcomers may need IDE “go to definition” or build errors to discover missing explicit imports when implicit sets differ between SDK versions or project types.

### Global usings (test project)

`NorthwindTraders.Tests` uses **`global using`** for shared test types (for example `Microsoft.AspNetCore.Mvc.Testing`, `System.Net.Http.Json`, `System.Text.Json`). **Benefits:** every test file gets the same baseline without copy-pasting; refactors that add a common dependency touch one file. **Trade-offs:** those dependencies are invisible at the top of each test file, which can make tests harder to read in isolation or in code review; overusing global usings across the whole solution can create “hidden” coupling and noisier merge conflicts in a single `GlobalUsings.cs`.

The **API** and **Data** projects each have a `GlobalUsings.cs` for shared framework and project namespaces, so controllers and query classes stay short. **`Program.cs`** still declares additional file-level `using` lines where the top-level statements need types that are not covered by globals or for clarity at the host entry point.

### Database-first scaffold and startup bootstrap

The data model is **scaffolded** from SQL Server (see `scripts/scaffold-northwind.*`) rather than migrations-first. **Benefits:** the schema stays aligned with a canonical script (`instnwnd.sql`); good for brownfield or sample databases. **Trade-offs:** schema evolution is not expressed as versioned EF migrations in this repo; team process must decide when to re-scaffold versus hand-edit entities.

Development **auto-bootstrap** (`Northwind:ApplyInstnwndOnStartup`) speeds local onboarding. **Trade-offs:** startup does more I/O; it must stay safe for production (it is off in base `appsettings.json`).

### `Result<T>` instead of exceptions for expected failures

Queries return `Result<T>` for not-found, validation-style, and transient failures mapped to HTTP in one place. **Benefits:** control flow is explicit; logs and status codes stay consistent. **Trade-offs:** more boilerplate than “throw everywhere”; truly unexpected bugs may still surface as exceptions on a separate path.

### Rate limiting, observability, and validation

A **global sliding-window rate limiter** protects the API; **OpenTelemetry** traces and metrics can export to OTLP; **FluentValidation** runs before actions. **Trade-offs:** rate limits are a blunt instrument (IP-based partition); OTLP requires external config; disabling data annotations in favor of FluentValidation is a deliberate consistency choice over mixing two validation styles.

---

## What we would improve with more time

- **EF Core migrations** (or a documented workflow) alongside scaffold for safer, reviewable schema changes in shared environments.
- **Authentication and authorization** for the API and client if this moves beyond internal tools.
- **Stronger integration test coverage** (more endpoints, failure modes, and optionally Testcontainers for real SQL instead of only in-memory).
- **API versioning** and a published OpenAPI document as a contract for multiple clients.
- **Client UX**: loading/error states, pagination controls wired to list APIs, and E2E tests (Playwright or Cypress).
- **Directory bug fix**: resolve the `Directory` page `500 Internal Server Error` that occurs on initial loading.
- **CI pipeline** (build, test, lint, Docker image publish) and dependency scanning.
- **Configuration hardening** for production: secrets from a vault or environment-only, stricter CORS, and documented resource limits for Docker SQL.

---

## Operations (health, telemetry)

- **Liveness:** `GET /health/live` — process is up (orchestrators use for restarts).
- **Readiness:** `GET /health/ready` — includes EF Core / database check (use before routing traffic).
- **Tracing & metrics:** OpenTelemetry is enabled. Set `OTEL_EXPORTER_OTLP_ENDPOINT` (or `Observability:OtlpEndpoint` in config) to send traces and metrics to a collector (Grafana stack, Azure Monitor, etc.). In Development, `Observability:EnableConsoleExporter` defaults to `true` for local visibility.
- **Request logs:** ASP.NET Core HTTP logging records method, path, status, and duration (no bodies). Correlation id: send or receive header `X-Correlation-Id`; it is echoed on the response and attached to structured logs.

For a deeper walkthrough of patterns (validators, middleware, health checks), see [docs/PATTERNS_REPORT.md](docs/PATTERNS_REPORT.md).

---

## Project overview: architecture and repository layout

### Architecture at a glance

The solution is a **three-tier** setup: a **React (Vite) SPA** talks to an **ASP.NET Core** REST API, which uses **EF Core** against **SQL Server**. Cross-cutting concerns (validation, rate limiting, OpenTelemetry, correlation IDs, security headers, health checks) live in the API host. **Read/query** paths use injected query services in the Data project; they return **`Result<T>`** DTOs defined in Data, which controllers map to HTTP via shared extensions.

```mermaid
flowchart LR
  subgraph client [NorthwindTraders.Client]
    UI[React pages]
  end
  subgraph api [NorthwindTraders.Api]
    C[Controllers]
    V[FluentValidation]
    M[Middleware]
    P[Program.cs host]
  end
  subgraph data [NorthwindTraders.Data]
    Q[Query services]
    EF[NorthwindContext]
    DTO[Contracts DTOs]
  end
  DB[(SQL Server)]
  UI -->|HTTP /api| C
  C --> V
  C --> Q
  Q --> EF
  EF --> DB
  Q --> DTO
```

**Tests** (`NorthwindTraders.Tests`) reference the API with `WebApplicationFactory`, set the host environment to **Testing** so `appsettings.Testing.json` applies (including **InMemory** EF), and call HTTP endpoints without starting Docker.

### Solution projects

| Project | Role |
| -------- | -------- |
| **NorthwindTraders.Api** | HTTP API, DI composition, middleware, request models, validation, OpenAPI/Swagger UI, database bootstrap on startup (Development). |
| **NorthwindTraders.Data** | `NorthwindContext`, scaffolded entities, query interfaces/implementations, `Result<T>` / `ResultCodes`, API-facing DTOs under `Contracts/`, `AddCustomerQueries` / `AddProductQueries` registration. |
| **NorthwindTraders.Client** | TypeScript React app (React Router); calls `/api/...` via Vite proxy in dev or nginx in Docker. |
| **NorthwindTraders.Tests** | Integration tests against the full pipeline (minus real SQL). |

### Top-level repository structure

```text
NorthwindTraders/
├── Database/                 # instnwnd.sql (Northwind sample; copied into API output for bootstrap)
├── docs/                     # PATTERNS_REPORT.md and other notes
├── scripts/                  # *.command (Mac double-click), *.bat (Windows), scaffold scripts
├── .vscode/                  # tasks.json (optional IDE build tasks)
├── NorthwindTraders.Api/     # ASP.NET Core host
├── NorthwindTraders.Client/  # Vite + React SPA
├── NorthwindTraders.Data/    # EF Core + queries + DTOs
├── NorthwindTraders.Tests/   # Integration tests
├── docker-compose.yml
├── NorthwindTraders.slnx
└── README.md
```

### Backend (`NorthwindTraders.Api`)

| Area | Purpose |
| ---- | -------- |
| `Program.cs` | Builds the app: DbContext (SQL vs InMemory), health checks, rate limiter, compression, HTTP logging, FluentValidation, controllers, exception handler, middleware pipeline, `DatabaseBootstrap`. |
| `Controllers/` | Thin endpoints: bind query/route models, invoke `ICustomerQueries` / `IProductQueries`, return `Result.ToActionResult(...)`. |
| `Models/Requests/` | API input types (query strings, route values) validated by FluentValidation. |
| `Validation/` | Validators and shared limits (`ValidationLimits`). |
| `Extensions/` | HTTP mapping for `Result<T>` (`ResultHttpExtensions`). |
| `Middleware/` | Correlation id, security headers. |
| `Observability/` | OpenTelemetry registration helper. |
| `DatabaseBootstrap.cs` | Optional catalog + `instnwnd.sql` apply when configured. |
| `GlobalUsings.cs` | Project-wide usings for ASP.NET Core, EF, validation, Data, etc. |
| `Properties/` | `launchSettings.json`, assembly metadata. |

### Data layer (`NorthwindTraders.Data`)

| Area | Purpose |
| ---- | -------- |
| `NorthwindContext.cs` | EF Core `DbContext` for the Northwind model (scaffolded). |
| `Models/Northwind/` | Entity classes generated from the database (large set of `.cs` files). |
| `Contracts/` | Serializable DTOs returned to the API (customer summaries, detail, order history, product rows). |
| `Queries/` | `ICustomerQueries` / `IProductQueries` and implementations using `NorthwindContext`. |
| `Results/` | `Result<T>`, `ResultCodes`. |
| `DataServiceExtensions.cs` | `IServiceCollection` extension methods to register queries. |
| `GlobalUsings.cs` | EF, logging, DI, internal namespaces for queries and models. |

### Frontend (`NorthwindTraders.Client`)

| Area | Purpose |
| ---- | -------- |
| `src/App.tsx` | Router: `/customers`, `/customers/:customerId`, `/products`. |
| `src/pages/` | Screen components (`CustomersPage`, `CustomerDetailPage`, `ProductsPage`). |
| `src/components/` | Shared UI (e.g. `Layout`). |
| `src/api/http.ts` | Fetch helpers / base URL behavior for the API. |
| `src/types/` | TypeScript types aligned with API JSON. |
| `vite.config.ts` | Dev server and `/api` proxy to the backend. |

### Tests (`NorthwindTraders.Tests`)

| File / area | Purpose |
| ----------- | -------- |
| `TestingWebApplicationFactory.cs` | Custom factory: `ASPNETCORE_ENVIRONMENT=Testing` so `appsettings.Testing.json` and in-memory EF are used. |
| `*ApiTests.cs` | HTTP integration tests for customer/product endpoints. |
| `*Json.cs` | Deserialize-only types or helpers for asserting response shapes. |
| `GlobalUsings.cs` | Common test usings (`WebApplicationFactory`, `HttpClient` JSON extensions). |

This layout keeps **HTTP and validation** in the API, **persistence and business-shaped reads** in Data, and **presentation** in the Client, with tests verifying the API surface as deployed.

---

## AI tools usage

AI assistance (Claude) was used during development for the following tasks. Prompts are included inline.

### Database scaffolding scripts

> "Generate shell and batch scripts to re-scaffold EF Core entities from a live Northwind database using `dotnet-ef dbcontext scaffold`, targeting the NorthwindTraders.Data project."

The result is `scripts/scaffold-northwind.command` (macOS) and `scripts/scaffold-northwind.bat` (Windows), which automate the database-first model regeneration with consistent options (output dir, namespaces, `--force`, `--no-onconfiguring`).

### Endpoint summaries and OpenAPI descriptions

> "Add XML documentation comments to controllers, actions, DTOs, and request models using `/// <summary>...</summary>` (and related XML tags where useful). Include query parameter semantics, response shapes, and error codes so Swagger/OpenAPI shows richer descriptions."

This produced richer endpoint metadata in Swagger UI from XML comments on controllers/actions and model types under `Contracts/` and `Models/Requests/`.

### Integration test scaffolding

> "Write xUnit integration tests using `WebApplicationFactory` with an in-memory EF Core provider. Cover customer list (with order count), name filtering, empty results, customer detail, customer orders (total value and line count), 404 for unknown ID, and 400 for invalid page size and malformed customer ID."

The result is `CustomersApiTests.cs` and the supporting test DTOs (`CustomerSummaryJson`, `CustomerDetailJson`, `OrderHistoryJson`, `PagedResultJson`).

### Code review and patterns report

> "Review the codebase for architecture patterns, potential improvements, and consistency. Document findings as a patterns report covering validation, middleware, observability, error handling, and data access."

This produced `docs/PATTERNS_REPORT.md` and `docs/CODE_REVIEW.md` (kept outside version control in the `docs/` folder).

### README and documentation

> "Write a comprehensive README covering local setup (Docker and non-Docker), test execution, EF scaffold workflow, architecture overview with a Mermaid diagram, assumptions and trade-offs, and a repository layout reference."

The result is this `README.md`.

### General assistance

AI was also used for smaller tasks throughout development:

- **Global usings refactoring** — identifying which `using` directives could be centralized into `GlobalUsings.cs` for each project.
- **Validation rules** — drafting FluentValidation validators with consistent limits and error messages across all request models.
- **Docker Compose configuration** — structuring the multi-service compose file with health checks, volume mounts, and Apple Silicon compatibility notes.
