# DonationHub API

> A bilingual (`en` / `ar`), concurrency-safe charitable crowdfunding & donation backend built with **.NET 10**, **Clean/Layered Architecture**, **SQL Server**, and **Redis**.

DonationHub powers campaign discovery, category management, role- and ownership-guarded campaign administration, and end-to-end donation pledging & receipt issuance—complete with distributed caching, localized `ProblemDetails` responses, rate limiting, and Scalar OpenAPI documentation.

---

## Table of Contents

- [What's New in Sprint 3](#whats-new-in-sprint-3)
- [Architecture Overview](#architecture-overview)
- [Getting Started](#getting-started)
  - [Prerequisites](#prerequisites)
  - [Run the Full Stack with Docker Compose](#run-the-full-stack-with-docker-compose)
  - [1. Run Redis with Docker](#1-run-redis-with-docker)
  - [2. Configure `appsettings.json` & User Secrets](#2-configure-appsettingsjson--user-secrets)
  - [3. Apply Database Migrations](#3-apply-database-migrations)
  - [4. Run the API & Explore Scalar](#4-run-the-api--explore-scalar)
- [How to Try Sprint 3 Features](#how-to-try-sprint-3-features)
  - [Testing `Accept-Language` (`en` / `ar`)](#testing-accept-language-en--ar)
  - [Testing Rate Limiting (`429 Too Many Requests`)](#testing-rate-limiting-429-too-many-requests)
  - [Testing Donations & Receipt Generation](#testing-donations--receipt-generation)
- [Cache Invalidation Strategy](#cache-invalidation-strategy)
- [API Endpoints & Pagination](#api-endpoints--pagination)
- [Design Decisions & Trade-Offs](#design-decisions--trade-offs)
- [Running Tests](#running-tests)
- [Solution Structure](#solution-structure)

---

## What's New in Sprint 3

- **Donations Module & Sequential Receipts**: Donors, Campaign Managers, and Admins can pledge donations (`POST /api/v1/campaign/{campaignId}/donations`), and Admins can mark donations as succeeded (`POST /api/v1/admin/donations/{id}/mark-succeeded`), updating `Campaign.RaisedAmount`, auto-completing campaigns that reach `GoalAmount`, and issuing unique `DN-{Year}-{Seq:D6}` receipt numbers backed by a SQL Server `SEQUENCE` (`dbo.receipt_seq`).
- **Distributed Caching with Redis (`ICacheService`)**: `DistributedCacheService` (via `IDistributedCache` + `StackExchange.Redis`) caches public category lists, campaign lists, success stories, and campaign details with versioned invalidation and graceful DB fallback if Redis is unavailable.
- **Full Bilingual Localization (`en` / `ar`)**: Replaced the Sprint 1–2 placeholder with ASP.NET Core `RequestLocalization` (`AcceptLanguageHeaderRequestCultureProvider`) and `SharedResources` (`.resx`) covering data-annotation validation errors, domain/API `ProblemDetailsDto` errors, auth responses, and localized entity projections.
- **API Versioning & Rate Limiting (`429`)**: Added URL-segment versioning (`/api/v1/...`) and fixed-window rate limiters (global per-IP, `"auth"` per-IP, and `"donations"` per-user) returning localized `application/problem+json` `429` responses with `Retry-After` headers.
- **Resource-Based Authorization & CORS Hardening**: Added `CampaignOwnershipHandler` (`CampaignOwnershipRequirement`) so `CampaignManager` users can only mutate campaigns they created, returning `404` on unauthorized cross-user access, and configured `AllowFrontendApp` CORS policy from `CorsOptions`.
- **Pagination, Filtering & Sorting**: Added server-side `PagedList<T>` queries across active campaigns, success stories, personal campaigns/donations (`/mine`), and admin donation filters.

---

## Architecture Overview

```mermaid
flowchart LR
    Client["Client / Browser / Scalar"] --> CORS["CORS (AllowFrontendApp)"]
    CORS --> Loc["RequestLocalization (Accept-Language: en | ar)"]
    Loc --> Ex["GlobalExceptionHandler (ProblemDetailsDto)"]
    Ex --> AuthN["JWT Bearer Authentication"]
    AuthN --> RL["RateLimiter (Global / Auth / Donations)"]
    RL --> AuthZ["Authorization (Roles + CampaignOwnershipHandler)"]
    AuthZ --> Ctrl["Versioned Controllers (/api/v1/...)"]
    Ctrl --> Med["MediatR + ValidationBehavior"]
    Med --> Cache["ICacheService (Redis DistributedCacheService)"]
    Med --> Db["EF Core + UnitOfWork + IQuery (SQL Server)"]
```

---

## Getting Started

### Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- SQL Server (LocalDB or SQL Server instance)
- Docker Desktop / Docker Engine (for the Compose stack or local Redis)
- Entity Framework Core CLI tools:

```powershell
dotnet tool install --global dotnet-ef
dotnet --version
dotnet ef --version
```

### Run the Full Stack with Docker Compose

The Compose setup runs the API, SQL Server, Redis, Seq, and Mailpit. The example environment file contains local-only passwords; change them before using this setup outside your development machine.

For an explanation of the Dockerfile, Compose files, environment variables, and first run, see [docker.md](docker.md).

If this is a fresh checkout, complete [Step 2](#2-configure-appsettingsjson--user-secrets) first. The migration command below runs EF Core from your host against the SQL Server container.

```powershell
Copy-Item .env.example .env
```

Start the dependencies first, then apply the EF Core migrations to the SQL Server container:

```powershell
docker compose up -d --wait sqlserver redis seq mailpit

$saPassword = (Get-Content .env | Where-Object { $_ -like 'MSSQL_SA_PASSWORD=*' } | Select-Object -First 1).Substring('MSSQL_SA_PASSWORD='.Length)
$env:ConnectionStrings__DefaultConnection = "Server=localhost,1433;Database=DonationHub_v3;User Id=sa;Password=$saPassword;TrustServerCertificate=True;Encrypt=False"
dotnet ef database update --project DonationHub.Infrastructure --startup-project DonationHub.API
Remove-Item Env:\ConnectionStrings__DefaultConnection

docker compose up --build -d donationhub-api
```

The API is available at [http://localhost:8082](http://localhost:8082); the Scalar docs are at [http://localhost:8082/scalar/v1](http://localhost:8082/scalar/v1). Seq is at [http://localhost:8081](http://localhost:8081), and Mailpit is at [http://localhost:8025](http://localhost:8025). The local Seq and Hangfire dashboard credentials are in `.env`.

To stop the stack without deleting its database and other named volumes, run `docker compose down`.

### 1. Run Redis with Docker

For host-only API development, start the Redis service from [docker-compose.yml](docker-compose.yml) (exposed on `localhost:6379`):

```powershell
docker compose up -d redis
```

Verify Redis is running and responding:

```powershell
docker compose exec redis redis-cli ping
# Expected output: PONG
```

> **Note:** Redis is treated strictly as a cache, not a primary store. If Redis is stopped or unreachable, `DistributedCacheService` logs a warning and falls back to executing the database read query directly.

### 2. Configure `appsettings.json` & User Secrets

Copy [appsettings-example.json](DonationHub.API/appsettings-example.json) to `DonationHub.API/appsettings.json` (`appsettings.json` is gitignored—never commit real secrets or connection strings).

Because `CorsOptions` and `JwtOptions` are validated on startup (`ValidateOnStart()`), ensure `DonationHub.API/appsettings.json` includes `ConnectionStrings`, `JwtOptions`, `AdminSeedOptions`, `Cache`, `RateLimitOptions`, `Redis`, and `CorsOptions`:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Database=DonationHub;Trusted_Connection=True;TrustServerCertificate=True"
  },
  "JwtOptions": {
    "Issuer": "DonationHub",
    "Audience": "DonationHubUsers",
    "ExpiryMinutes": 60,
    "RefreshTokenExpiryDays": 7
  },
  "AdminSeedOptions": {
    "Email": "Admin@gmail.com",
    "FullName": "System Admin"
  },
  "CorsOptions": {
    "AllowedOrigins": [ "http://localhost:3000" ]
  },
  "Redis": {
    "Configuration": "localhost:6379"
  }
}
```

Next, store sensitive values outside the repository using ASP.NET Core **User Secrets** (the project is already configured with a `UserSecretsId` in [DonationHub.API.csproj](DonationHub.API/DonationHub.API.csproj)):

```powershell
# 1. Set a JWT signing key (minimum 32 characters)
dotnet user-secrets set "JwtOptions:SecretKey" "<your-private-at-least-32-character-secret-key>" --project DonationHub.API

# 2. Set the seeded Admin password
dotnet user-secrets set "AdminSeedOptions:Password" "<strong-local-admin-password>" --project DonationHub.API

# 3. Verify stored secrets
dotnet user-secrets list --project DonationHub.API
```

#### Development Seeded Accounts

When running in `Development` with an empty users table, [UsersSeeder.cs](DonationHub.Infrastructure/Data/Seeding/Users/UsersSeeder.cs) seeds:

| Role | Email | Password |
|---|---|---|
| `Admin` | Value in `AdminSeedOptions:Email` | Value in `AdminSeedOptions:Password` (user secrets) |
| `Donor` | `donor@example.com` | `Donor@1234` |
| `CampaignManager` | `campaignmanager@example.com` | `CampaignManager@1234` |

### 3. Apply Database Migrations

Run EF Core migrations from the repository root (this creates tables as well as the `dbo.receipt_seq` SQL Server sequence):

```powershell
dotnet ef database update --project DonationHub.Infrastructure --startup-project DonationHub.API
```

Useful migration commands during development:

```powershell
dotnet ef migrations add <MigrationName> --project DonationHub.Infrastructure --startup-project DonationHub.API
dotnet ef migrations remove --project DonationHub.Infrastructure --startup-project DonationHub.API
```

### 4. Run the API & Explore Scalar

```powershell
dotnet restore DonationHub.slnx
dotnet run --project DonationHub.API
```

- Default profiles listen on `https://localhost:7282` and `http://localhost:5220` (check the console output for the exact bound URLs).
- Open **Scalar API Reference** at `https://localhost:7282/scalar/v1` (OpenAPI spec at `/openapi/v1.json`).

To authenticate in Scalar:
1. Call `POST /api/v1/auth/login` with a seeded account (e.g. `donor@example.com` / `Donor@1234`).
2. Copy `accessToken` from the response (the `refreshToken` is set automatically as an `HttpOnly`, `Secure`, `SameSite=Strict` cookie).
3. In Scalar's **Auth** panel, choose `Bearer` and paste only the token string.
4. Call protected endpoints like `GET /api/v1/auth/me` or `GET /api/v1/donations/mine`.

---

## How to Try Sprint 3 Features

### Testing `Accept-Language` (`en` / `ar`)

Localization uses **only** `AcceptLanguageHeaderRequestCultureProvider` (`en` default, `ar` supported) and echoes the resolved culture in response headers (`Content-Language`).

- **Localized campaign fields**:
  ```powershell
  curl.exe -s "http://localhost:5220/api/v1/campaign" -H "Accept-Language: ar"
  curl.exe -s "http://localhost:5220/api/v1/campaign" -H "Accept-Language: en"
  ```
- **Localized validation & error responses (`application/problem+json`)**:
  ```powershell
  # Trigger a localized 404 or validation error in Arabic vs English
  curl.exe -i "http://localhost:5220/api/v1/campaign/00000000-0000-0000-0000-000000000001" -H "Accept-Language: ar"
  curl.exe -i "http://localhost:5220/api/v1/campaign/00000000-0000-0000-0000-000000000001" -H "Accept-Language: en"
  ```

### Testing Rate Limiting (`429 Too Many Requests`)

By default, `AuthRequestsPerMinute` is `10` requests per minute per client IP on `register`, `login`, and `refresh` (and `GlobalRequestsPerMinute` is `100`). Send 12 rapid login requests in PowerShell to trigger `429`:

```powershell
1..12 | ForEach-Object {
    try {
        $resp = Invoke-WebRequest -Uri "http://localhost:5220/api/v1/auth/login" `
            -Method Post `
            -ContentType "application/json" `
            -Headers @{ "Accept-Language" = "ar" } `
            -Body '{"email":"donor@example.com","password":"wrong-password"}'
        Write-Host "Request $_ -> $($resp.StatusCode)"
    }
    catch {
        $r = $_.Exception.Response
        $retryAfter = $r.Headers["Retry-After"]
        $body = $_.ErrorDetails.Message
        Write-Host "Request $_ -> $([int]$r.StatusCode) | Retry-After: $retryAfter | Body: $body"
    }
}
```

Requests 11 and 12 return `429 Too Many Requests`, a `Retry-After` header (in seconds), and a localized `ProblemDetailsDto` body with `code: "Common.RateLimited"`.

### Testing Donations & Receipt Generation

1. Log in as `Donor` (or `Admin`) and copy the `accessToken`.
2. Create a pending donation on an active campaign (`POST /api/v1/campaign/{campaignId}/donations` with `{ "amount": 100 }`) — returns `201 Created` with status `PENDING`.
3. Log in as `Admin` and call `POST /api/v1/admin/donations/{donationId}/mark-succeeded` — sets status to `SUCCEEDED`, assigns a sequential receipt (`DN-{Year}-{Seq:D6}`), adds the amount to `Campaign.RaisedAmount`, and invalidates cached campaign data.
4. See [DonationHub.API.http](DonationHub.API/DonationHub.API.http) for ready-to-run HTTP requests.

---

## Cache Invalidation Strategy

Caching is abstracted behind `ICacheService` and implemented by [DistributedCacheService.cs](DonationHub.Infrastructure/Implementations/DistributedCacheService.cs) using `IDistributedCache` (Redis). (An in-memory implementation, [MemoryCacheService.cs](DonationHub.Infrastructure/Implementations/MemoryCacheService.cs), also exists for non-Redis usage/testing.)

### Cache Keys, Durations & Invalidations

Durations are configured under the `Cache` section in `appsettings.json` ([CacheOptions.cs](DonationHub.Shared/Options/CacheOptions.cs)), and keys are built centrally in [CacheKeys.cs](DonationHub.Application/Common/Helpers/CacheKeys.cs):

| Resource | Exact Cache Key Shape | Scope | Absolute TTL | Sliding TTL | Invalidated When |
|---|---|---|---|---|---|
| **Categories List** | `categories:list:{ar\|en}:v={version}:page=1:size=20:cat=all:status=all:search=none:sort=none:admin={true\|false}` | `categories` | `60 min` | `15 min` | `CreateCategory`, `UpdateCategory`, `DeleteCategory` |
| **Campaign List** | `campaigns:list:{ar\|en}:v={version}:page={page}:size={pageSize}:cat={categoryId\|all}:status={status}:search={search\|none}:sort={sortBy\|createdAt}:{asc\|desc}:admin={true\|false}` | `campaigns` | `10 min` | `2 min` | `CreateCampaign`, `UpdateCampaign`, `UpdateCampaignStatus`, `DeleteCampaign`, `MarkDonationAsSucceeded` |
| **Success Stories** | `campaigns:success-stories:{ar\|en}:v={version}:page={page}:size={pageSize}:cat={categoryId\|all}:status=completed:search={search\|none}:sort={sortBy\|createdAt}:{asc\|desc}:admin={true\|false}` | `campaigns` | `10 min` | `2 min` | Same `campaigns` scope mutations above |
| **Campaign Detail** | `campaigns:detail:{ar\|en}:v={version}:{campaignId}:admin={true\|false}` | `campaigns` | `30 min` | `10 min` | Same `campaigns` scope mutations above |
| **Scope Version Keys** | `cache:version:categories`, `cache:version:campaigns` | — | `365 days` | None | Rotated to a new `Guid("N")` on `InvalidateAsync(scope)` |

### How Invalidation Works (Versioned Keys)

`IDistributedCache` does not support wildcard or prefix deletion (`DEL campaigns:list:*`). Rather than issuing `SCAN`/`KEYS` commands against Redis on every write, every cached entry embeds `v={version}` from `cache:version:{scope}`:
1. On read, the handler fetches the current scope version via `GetVersionAsync(scope)` and reads/writes the versioned key.
2. On write (`Create`/`Update`/`Delete` or `MarkDonationAsSucceeded`), the handler calls `InvalidateAsync(scope)`, which overwrites `cache:version:{scope}` with a fresh `Guid`.
3. All old pages, sort combinations, filters, and both `ar`/`en` & `admin=true/false` variants become unreachable in **O(1)** time and expire automatically via their TTLs.

### What Is Never Cached

- **User-specific & authorization-dependent endpoints**: `GET /api/v1/campaign/mine`, `GET /api/v1/donations/mine`, `GET /api/v1/donations/{id}`, `GET /api/v1/admin/donations`, and `GET /api/v1/auth/me` bypass the shared cache completely so private data is never served across users.
- **Single category lookup**: `GET /api/v1/categories/{id}` queries directly without caching.

### Redis Failure Fallback

Every Redis call in `DistributedCacheService` catches non-cancellation exceptions, logs a warning, and lets the handler execute its database query factory (`GetOrCreateAsync`) or generate a process-unique version string—keeping the API available even if Redis goes down.

---

## API Endpoints & Pagination

All endpoints are versioned under `/api/v1`.

### Auth (`/api/v1/auth`)

| Method | Route | Access | Rate Limit | Notes |
|---|---|---|---|---|
| `POST` | `/api/v1/auth/register` | Public | `auth` (10/min per IP) | Registers donor, returns JWT + sets `refreshToken` cookie |
| `POST` | `/api/v1/auth/login` | Public | `auth` (10/min per IP) | Returns JWT + sets `refreshToken` cookie |
| `POST` | `/api/v1/auth/refresh` | Public (cookie) | `auth` (10/min per IP) | Rotates access & refresh tokens |
| `POST` | `/api/v1/auth/logout` | Authenticated | Global (100/min per IP) | Revokes refresh token and clears cookie |
| `GET` | `/api/v1/auth/me` | Authenticated | Global (100/min per IP) | Returns signed-in user profile |

### Categories (`/api/v1/categories`)

| Method | Route | Access | Notes |
|---|---|---|---|
| `GET` | `/api/v1/categories` | Public | Cached (`categories` scope, localized) |
| `GET` | `/api/v1/categories/{id}` | Public | Direct DB read (localized) |
| `POST` | `/api/v1/categories` | `Admin` | Invalidates `categories` cache |
| `PUT` | `/api/v1/categories/{id}` | `Admin` | Invalidates `categories` cache |
| `DELETE` | `/api/v1/categories/{id}` | `Admin` | Soft-deleted via interceptor; invalidates `categories` cache |

### Campaigns (`/api/v1/campaign`)

| Method | Route | Access | Notes |
|---|---|---|---|
| `GET` | `/api/v1/campaign` | Public | Cached paged active campaigns (Admin/Manager can filter `status`) |
| `GET` | `/api/v1/campaign/success-stories` | Public | Cached paged completed campaigns |
| `GET` | `/api/v1/campaign/{id}` | Public | Cached campaign detail |
| `GET` | `/api/v1/campaign/mine` | Authenticated | Campaigns created by current user (never cached) |
| `POST` | `/api/v1/campaign` | `CanManageCampaigns` (`Admin`, `CampaignManager`) | Creates campaign; invalidates `campaigns` cache |
| `PUT` | `/api/v1/campaign/{id}` | `CanManageCampaigns` + `CampaignOwnershipRequirement` | Optimistic concurrency (`rowVersion`); returns `404` if not owner |
| `PATCH` | `/api/v1/campaign/{id}` | `CanManageCampaigns` + `CampaignOwnershipRequirement` | Updates status with `rowVersion`; returns `404` if not owner |
| `DELETE` | `/api/v1/campaign/{id}` | `CanManageCampaigns` + `CampaignOwnershipRequirement` | Soft-deletes campaign; returns `404` if not owner |
| `POST` | `/api/v1/campaign/{campaignId}/donations` | `Donor`, `CampaignManager`, `Admin` | Creates a `PENDING` donation |

### Donations & Admin (`/api/v1/donations`, `/api/v1/admin`)

| Method | Route | Access | Notes |
|---|---|---|---|
| `GET` | `/api/v1/donations/mine` | Authenticated | Signed-in user's donations (server-enforced `DonorUserId`) |
| `GET` | `/api/v1/donations/{id}` | Authenticated | Owner or `Admin` only; returns `404` for another user's donation |
| `GET` | `/api/v1/admin/donations` | `Admin` | Filters: `status`, `campaignId`, `donorId`, `from`, `to` |
| `POST` | `/api/v1/admin/donations/{id}/mark-succeeded` | `Admin` | Marks donation succeeded, generates receipt, updates `RaisedAmount` |
| `POST` | `/api/v1/admin/staff` | `Admin` | Creates staff (`Admin` / `CampaignManager`) accounts |

### Pagination, Filtering & Sorting

List endpoints accept `page` (default `1`, values `< 1` clamped to `1`), `pageSize` (default `20`, capped at `50`), `search` (matches title in the current `Accept-Language`), `categoryId`, `sortBy` (`endDate`, `raisedAmount`, `createdAt`; fallback `createdAt` descending), and `descending`. All filtering, `Count`, stable ordering (with ID tie-breaker), and `Skip`/`Take` execute in SQL via EF Core before materialization.

```json
{
  "items": [],
  "page": 1,
  "pageSize": 20,
  "totalCount": 0,
  "totalPages": 0
}
```

---

## Design Decisions & Trade-Offs

### 1. Making `RaisedAmount` Concurrency-Safe (`RowVersion` vs `ExecuteUpdateAsync`)
- **How it works**: `Campaign` defines a SQL Server `rowversion` concurrency token (`builder.Property(c => c.rowVersion).IsRowVersion()` in [CampaignConfigurations.cs](DonationHub.Infrastructure/Data/Configurations/CampaignConfigurations.cs)). When `MarkDonationAsSucceededCommandHandler` loads the `Campaign`, calls `campaign.AddDonation(...)`, and saves via `UnitOfWork`, EF Core emits `UPDATE Campaigns SET ... WHERE Id = @id AND rowVersion = @original`. If two concurrent requests try to update the same campaign simultaneously, SQL Server updates `0` rows for the second request, EF Core throws `DbUpdateConcurrencyException`, and `UnitOfWork.SavaChangesAsync` maps it to `CommonErrors.ConcurrencyConflict` (`409 Conflict`).
- **Why `RowVersion` (with optional retry) over `ExecuteUpdateAsync`?**
  - `ExecuteUpdateAsync` (`SET RaisedAmount = RaisedAmount + @amount`) is great for pure atomic counters without loading the entity, **but** it bypasses EF Core's change tracker and domain entity methods.
  - In DonationHub, adding a donation isn't just arithmetic—`Campaign.AddDonation(...)` validates campaign active status, checks `EndDate`, updates `RaisedAmount`, and transitions `CampaignStatus` to `COMPLETED` if `RaisedAmount >= GoalAmount`. Using `rowVersion` keeps all domain invariants inside `Campaign` and updates both `Donation` and `Campaign` in one tracked save.
  - **Trade-off**: Under high contention on a popular campaign, concurrent requests can collide with `409 Conflict` unless the caller or a bounded retry loop reloads the latest `Campaign` and re-applies `AddDonation`. Currently, `UnitOfWork` surfaces `CommonErrors.ConcurrencyConflict` (`409`) directly so conflicting updates are never silently lost.

### 2. Single `SaveChangesAsync` vs Explicit Database Transactions
- **When a single `SaveChangesAsync` is sufficient**: `MarkDonationAsSucceededCommandHandler` mutates both `Donation` (status, `CompletedAt`, `ReceiptNumber`) and `Campaign` (`RaisedAmount`, optional `CampaignStatus = COMPLETED`) through the same `ApplicationDbContext` and commits once via `_unitOfWork.SavaChangesAsync()`. EF Core automatically wraps a single `SaveChangesAsync` in an implicit database transaction, so both writes succeed or fail atomically.
- **When an explicit transaction (`BeginTransactionAsync`) is needed**: When an operation requires **multiple `SaveChangesAsync` calls**, combines EF Core tracked changes with separate raw SQL statements that must roll back together, or needs an explicit isolation level (e.g. `RepeatableRead` / `Serializable`) across multiple reads and writes. (Note: `SequenceGenerator` calls `SELECT NEXT VALUE FOR dbo.receipt_seq` before `SaveChangesAsync`; SQL Server sequences are intentionally non-transactional so uniqueness holds even without holding transaction locks.)

### 3. Guaranteeing `ReceiptNumber` Uniqueness
- **Implementation**: [ApplicationDbContext.cs](DonationHub.Infrastructure/Data/ApplicationDbContext.cs) and migration `AddReciptSequenceNumber` define a SQL Server `SEQUENCE` (`dbo.receipt_seq`, starting at `1`, incrementing by `1`). [SequenceGenerator.cs](DonationHub.Infrastructure/Implementations/SequenceGenerator.cs) executes `SELECT NEXT VALUE FOR dbo.receipt_seq`, and `Donation.GenerateReceiptNumber` formats `DN-{UtcNow.Year}-{seq:D6}` (e.g. `DN-2026-000001`).
- **Why a DB sequence instead of `MAX(...) + 1` or GUIDs?** `MAX(...) + 1` suffers from race conditions under concurrency unless serialized with expensive locks; GUIDs are unique but not human-friendly for receipts. A SQL Server `SEQUENCE` is atomic, lock-free, and guaranteed unique across concurrent threads/instances.
- **Trade-off**: Because sequences do not roll back if `SaveChangesAsync` fails (e.g. on a concurrency conflict), receipt numbers can have occasional gaps—an acceptable trade-off for guaranteed uniqueness without contention.

### 4. Returning `404 Not Found` Instead of `403 Forbidden` for Another User's Resource
- **Where used**: `UpdateCampaignHandler`, `UpdateCampaignStatusCommandHandler`, `DeleteCampaignCommandHandler` (returning `CampaignErrors.NotFound` when `CampaignOwnershipRequirement` fails), and `DonationByIdSpecification` (filtering `isAdmin || donation.DonorUserId == donorId` so unauthorized lookups return `null` -> `DonationErrors.NotFound`).
- **Rationale**: Returning `403 Forbidden` tells an attacker *"a campaign or donation with this GUID exists, and it belongs to someone else"* (resource existence / ID enumeration leak). Returning `404` makes unauthorized resources indistinguishable from non-existent ones.
- **Trade-off**: Slightly less explicit client debugging when a caller mistakes a permission error for a bad ID; mitigated internally via server logs and `TraceId` on `ProblemDetailsDto`.

### 5. Why a Role Check Alone Is Not Enough for `PUT /api/v1/campaign/{id}`
- `[Authorize(Policy = Policies.CanManageCampaigns)]` on `CampaignsController.Update` runs **before** the action executes and only inspects JWT role claims (`Admin` or `CampaignManager`).
- A role check alone cannot tell whether Campaign Manager A owns Campaign X or Campaign Y—it would allow any `CampaignManager` to overwrite another manager's campaign.
- **Solution**: After loading the `Campaign` entity inside `UpdateCampaignHandler` (and `UpdateCampaignStatusCommandHandler` / `DeleteCampaignCommandHandler`), the handler invokes `IAuthorizationService.AuthorizeAsync(_currentUser.Principal, campaign, new CampaignOwnershipRequirement())`, handled by [CampaignOwnershipRequirement.cs](DonationHub.API/Authorization/CampaignOwnershipRequirement.cs): `Admin` succeeds unconditionally, while `CampaignManager` succeeds only if `campaign.CreatedByUserId == userId`.

### 6. Why Language Is in the Cache Key & How List Pages Are Invalidated with `IDistributedCache`
- **Language & Admin flag in keys**: Read handlers project different fields (`TitleAr` vs `TitleEn`, `DescriptionAr` vs `DescriptionEn`, `NameAr` vs `NameEn`) depending on `Accept-Language`, and expose extra fields/statuses when `isAdmin` is true. Omitting `{ar|en}` or `admin={true|false}` from keys would cause cache poisoning across languages or privilege levels.
- **List page invalidation**: `IDistributedCache` exposes only `Get`, `Set`, and `Remove` for exact keys—there is no prefix/wildcard delete. Scanning Redis keys (`SCAN`/`KEYS`) couples application code to Redis internals and scales poorly as key counts grow. Embedding a mutable scope version (`cache:version:{scope}`) in every key lets a single `SetAsync` invalidate all pages, filters, sort orders, and languages simultaneously.

### 7. Why the `donations` Rate-Limit Policy Is Per User While `auth` Is Per IP
- **`auth` (`10` req/min per IP)**: `register`, `login`, and `refresh` happen before the caller has a validated user identity. Partitioning by client IP defends against credential stuffing, brute-force password guessing, and mass account creation.
- **`donations` (`20` req/min per `user:{userId}`, IP fallback)**: Donation actions target authenticated users. Partitioning by user ID prevents one noisy donor behind a shared corporate/university NAT or mobile carrier IP from exhausting the limit for everyone else on that network, and stops one user from bypassing limits simply by switching IPs. (Configured in [RateLimitingExtensions.cs](DonationHub.API/RateLimiting/RateLimitingExtensions.cs); note that applying `[EnableRateLimiting(RateLimitPolicies.Donations)]` to donation endpoints activates this policy.)

### 8. Why CORS Is Not Server Protection
- CORS (`AllowFrontendApp` in [Program.cs](DonationHub.API/Program.cs)) only instructs **web browsers** which origins, HTTP methods (`GET`, `POST`, `PUT`, `PATCH`, `DELETE`), and headers (`Accept`, `Authorization`, `Content-Type`) are allowed to read cross-origin responses.
- Non-browser clients (`curl`, Postman, automated scripts, mobile apps) ignore CORS completely and can send any `Origin` header they like. Real server security comes from JWT authentication, role + ownership authorization, FluentValidation/domain invariants, and rate limiting.

### 9. Foundational Architecture Choices (Sprints 1–2)
- **Layered Architecture & CQRS (`MediatR`)**: Clear separation between `API`, `Application`, `Domain`, `Infrastructure`, and `Shared`, with pipeline `ValidationBehavior` running FluentValidation before handlers.
- **`IUnitOfWork` + Separate Read Contract (`IQuery<TEntity, TResult>`) + Specifications**: Keeps tracked writes separate from no-tracking projected reads and encapsulates query filters/pagination/sorting in reusable specifications.
- **Soft-Delete Interceptor**: `SoftDeleteInterceptor` converts deletes on `ISoftDeletable` entities (`Category`, `Campaign`) into `IsDeleted = true` + `DeletedAtUtc`, paired with global EF query filters.
- **Options Validation & `Result` Pattern**: `ValidateDataAnnotations().ValidateOnStart()` catches misconfigurations at boot; domain/application outcomes return `Result<T>` mapped to localized `ProblemDetailsDto`.

---

## Running Tests

Run the entire solution test suite from the repository root:

```powershell
dotnet test .\DonationHub.slnx
```

Or run individual test projects:

```powershell
dotnet test .\DonationHub.Domain.UnitTests\DonationHub.Domain.UnitTests.csproj
dotnet test .\DonationHub.Application.UnitTests\DonationHub.Application.UnitTests.csproj
dotnet test .\DontaionHub.IntegrationTests\DontaionHub.IntegrationTests.csproj
```

**Integration test notes**:
- Integration tests host the real API via Kestrel (`KestrelWebApplicationFactory`) against SQL Server.
- Set `TEST_DB_CONNECTION` to point at a fresh, empty test database (if unset, it defaults to `Server=.;Database=DonationHubTestDb_v5;Trusted_Connection=True;TrustServerCertificate=True`).
- Never point `TEST_DB_CONNECTION` at your development or production database.

```powershell
$env:TEST_DB_CONNECTION = "Server=.;Database=DonationHubTest_$(Get-Date -Format yyyyMMddHHmmss);Trusted_Connection=True;TrustServerCertificate=True"
dotnet test .\DontaionHub.IntegrationTests\DontaionHub.IntegrationTests.csproj
Remove-Item Env:TEST_DB_CONNECTION
```

---

## Solution Structure

| Project | Responsibility |
|---|---|
| `DonationHub.API` | Controllers, API versioning, rate limiting, CORS, localization, Scalar/OpenAPI, authorization handlers |
| `DonationHub.Application` | MediatR commands/queries, FluentValidation behaviors, specifications, cache key helpers, DTOs |
| `DonationHub.Domain` | Entities (`Campaign`, `Category`, `Donation`), value objects (`Money`), domain rules, `Result` & errors |
| `DonationHub.Infrastructure` | EF Core `ApplicationDbContext`, migrations (`dbo.receipt_seq`), Redis `DistributedCacheService`, Identity/JWT, seeders |
| `DonationHub.Shared` | Strongly-typed options (`JwtOptions`, `CacheOptions`, `RateLimitOptions`, `CorsOptions`, `DonationOptions`) & `SharedResources` (`.resx`) |
| `*.UnitTests` & `DontaionHub.IntegrationTests` | Domain unit tests, application handler/validator/spec unit tests, and RestAssured/Kestrel integration tests |
