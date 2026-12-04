# HeThongDangKySuKienVaCheckIn (Event Registration & Check-in System)

Phase 1: solution skeleton, Docker infrastructure (PostgreSQL + RabbitMQ in
WSL2/Ubuntu), EF Core data model, initial migration and database creation.
Phase 2: event management REST API in `EventApi` (CRUD `/events` with paging,
search/filter/sort, validation, unified JSON errors, Swagger/OpenAPI).
Registration/cancellation/check-in business logic is **not** implemented yet (later phases).

## Architecture (this development machine)

- .NET 10 applications run on **Windows** (Visual Studio / `dotnet run`), solution file `EventSystem.slnx`.
- PostgreSQL and RabbitMQ run in **Docker inside Ubuntu (WSL2)** and are reached from Windows through `localhost`.
  Do **not** use the container names (`event-postgres`, `event-rabbitmq`) in Windows connection strings.
- Windows path: `D:\HeThongDangKySuKienVaCheckIn`
- WSL path: `/mnt/d/HeThongDangKySuKienVaCheckIn`

## Prerequisites

- Windows + .NET SDK 10 (`dotnet --list-sdks`)
- WSL2 Ubuntu with Docker Engine + Docker Compose v2
- EF Core command-line tools: `dotnet ef --version` (this repo targets EF Core 10.0.16; install with
  `dotnet tool install --global dotnet-ef --version 10.0.16`)

## 1. Configure secrets (never commit `.env`)

```powershell
Copy-Item .env.example .env
# then edit .env and replace the change-me placeholders with local-only values
```

`.env` is ignored by Git (with the single exception of `.env.example`). Both Docker Compose and the
.NET apps read the same values:

- PostgreSQL: `POSTGRES_USER` (default `postgres`), `POSTGRES_PASSWORD` (**required**), `POSTGRES_DB` (default `EventDb`), `POSTGRES_PORT` (default `5432`)
- RabbitMQ: `RABBITMQ_USER` (default `eventuser`), `RABBITMQ_PASSWORD` (**required**), `RABBITMQ_PORT` (default `5672`), `RABBITMQ_MANAGEMENT_PORT` (default `15672`)

## 2. Start the infrastructure (WSL2 / Ubuntu)

```bash
cd /mnt/d/HeThongDangKySuKienVaCheckIn
docker compose up -d            # creates/starts event-postgres (postgres:16) and event-rabbitmq (rabbitmq:3-management)
docker compose ps               # both should become (healthy)
docker exec event-postgres pg_isready -U postgres -d EventDb
docker exec event-rabbitmq rabbitmq-diagnostics -q ping
```

Data survives container restarts in the named volumes `event_postgres_data` and `event_rabbitmq_data`.
**Never run `docker compose down -v`** — it would delete those volumes.

RabbitMQ management UI: <http://localhost:15672> (login with `RABBITMQ_USER` / `RABBITMQ_PASSWORD` from `.env`).

## 3. Load `.env` into the current Windows PowerShell session

The .NET apps do **not** read `.env` automatically. Load it before running EF commands or any app:

```powershell
Get-Content .\.env | ForEach-Object {
  if ($_ -match '^\s*([^#=\s]+)=(.*)$') { [Environment]::SetEnvironmentVariable($matches[1].Trim(), $matches[2].Trim()) }
}
```

Each new terminal needs this step (or set `POSTGRES_PASSWORD` / `ConnectionStrings__Default` in User Secrets / environment variables).

## 4. Build and apply the database migration (Windows)

```powershell
dotnet restore EventSystem.slnx
dotnet build EventSystem.slnx
dotnet ef database update --project EventApi\EventApi.csproj --startup-project EventApi\EventApi.csproj
dotnet ef migrations list --project EventApi\EventApi.csproj --startup-project EventApi\EventApi.csproj --no-build
```

Create a new migration after model changes:

```powershell
dotnet ef migrations add <Name> --project EventApi\EventApi.csproj --startup-project EventApi\EventApi.csproj
```

## 5. Run an application (Windows)

```powershell
dotnet run --project EventApi\EventApi.csproj        # http://localhost:5040 -> Swagger UI (Phase 2). Load .env first (step 3); if port 5040 is already in use, add --urls http://localhost:5041 and open that URL instead.
dotnet run --project DashboardService\DashboardService.csproj
dotnet run --project AuditWorker\AuditWorker.csproj
```

## Phase 2 - Event management API (`EventApi`)

Structure: `Controllers/EventsController.cs`, `Services/IEventService.cs` + `Services/EventService.cs`,
`DTOs/Requests` (`CreateEventRequest`, `UpdateEventRequest`, `EventListQuery`),
`DTOs/Responses` (`EventResponse`, `PagedEventsResponse<T>`, `ApiErrorResponse`),
`Exceptions` (`AppException`, `NotFoundException`, `ConflictException`),
`Middleware` (`GlobalExceptionHandler`, `ApiErrorResponseWriter`). Data comes from PostgreSQL via EF Core;
entities are never returned directly.

| Method | Route | Success | Errors |
|---|---|---|---|
| POST | `/events` | 201 + `Location` header | 400 invalid input |
| GET | `/events?page=1&pageSize=10&keyword=&location=&sortBy=startTime&descending=false` | 200 paged list | 400 invalid query |
| GET | `/events/{id}` | 200 detail (+ `registeredCount`) | 404 not found |
| PUT | `/events/{id}` | 200 updated event | 400 invalid input; 404; 409 capacity below valid registrations |
| DELETE | `/events/{id}` | 204 (only when no registrations) | 404; 409 event already has registrations |

Validation: `Name`/`Location` required (max 256), `Description` max 1024, `EndTime > StartTime`
(also enforced by DB check constraints), `Capacity > 0`; model-binding errors return the unified
`ApiErrorResponse` JSON (`statusCode`, `message`, `errors` by field, `traceId`, `timestamp`).
List query: `page >= 1`, `pageSize` 1-100 (clamped), `keyword`/`location` are case-insensitive contains
matches, `sortBy` one of `startTime` (default), `endTime`, `createdAt`, `capacity`, `name`.

Swagger: UI at `http://localhost:5040/` (Development only), Swashbuckle document at
`/swagger/v1/swagger.json`; the built-in OpenAPI document from Phase 1 remains at `/openapi/v1.json`.
Ready-made requests are in `EventApi/EventApi.http`.

## Configuration model

- `appsettings*.json` contains the password-free base connections (`Host=localhost;Port=5432;Database=EventDb;Username=postgres` and RabbitMQ `localhost:5672`, user `eventuser`, no password).
- Real passwords are injected at runtime from environment variables: `POSTGRES_PASSWORD` (and, in later phases, `RABBITMQ_PASSWORD` / `RabbitMQ__Password`), or a full `ConnectionStrings__Default` environment variable / User Secrets value. `EventApi` merges `POSTGRES_PASSWORD` into the connection string with `NpgsqlConnectionStringBuilder`; the design-time factory does the same for EF commands.
- Connection names may include `ConnectionStrings:Default` in `appsettings.json` and be overridden with the environment variable `ConnectionStrings__Default` (the `:` separator env-var form is not usable on Windows).

## Data model (Shared)

Entities in `Shared/Entities`: `Event`, `Participant`, `Registration`, `CheckIn`, `AuditLog`.
Enums in `Shared/Enums`: `RegistrationStatus` (`Registered`, `Cancelled`), `CheckInStatus` (`CheckedIn`, `Failed`).
Event contracts in `Shared/Events`: `ParticipantRegistered`, `ParticipantCancelled`, `ParticipantCheckedIn` (contracts only — no publisher/consumer yet).

Key constraints (migration `20261211140054_InitialCreate`):

- Unique: `Participant.Email`, `Registration.RegistrationCode`, `(Registration.EventId, Registration.ParticipantId)`, `CheckIn.RegistrationId` (one-to-one).
- Foreign keys: `Registration -> Event` (Cascade), `Registration -> Participant` (Restrict), `CheckIn -> Registration` (Cascade).
- Check constraints: `Events.EndTime > Events.StartTime`, `Events.Capacity > 0`, participant email format.
- Query indexes on start time, event/participant ids, check-in time and audit fields.

## Phase 1 verification checklist

- [x] `docker compose ps` — `event-postgres` + `event-rabbitmq` healthy
- [x] `rabbitmq-diagnostics -q ping` succeeds; management UI returns HTTP 200 at `localhost:15672`
- [x] `dotnet build EventSystem.slnx` succeeds on Windows
- [x] `dotnet ef database update` applied `20261211140054_InitialCreate`
- [x] `EventDb` contains `Events`, `Participants`, `Registrations`, `CheckIns`, `AuditLogs`, `__EFMigrationsHistory`
- [x] Restarting `event-postgres` keeps all tables (named volume persistence)
- [x] EventApi starts on Windows and answers on `localhost:5040`