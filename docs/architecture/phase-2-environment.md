# Phase 2 — Development Environment Setup (Baseline)

**Status:** In progress / baseline scaffold created  
**Date:** 2026-12-15

## What was created

### Solution / projects
- `BankSystem.slnx` (solution)
- Backend (Clean Architecture):
  - `src/Backend/BankSystem.Domain/` (domain model, value objects, rules)
  - `src/Backend/BankSystem.Application/` (use cases, DTOs, validators, interfaces)
  - `src/Backend/BankSystem.Infrastructure/` (shared infrastructure)
  - `src/Backend/BankSystem.Infrastructure.SqlServer/` (SQL Server EF Core DbContext + DI)
  - `src/Backend/BankSystem.Infrastructure.PostgreSql/` (PostgreSQL EF Core DbContext + DI)
  - `src/Backend/BankSystem.Infrastructure.Kyc.Didit/` (Didit integration placeholder + DI)
  - `src/Backend/BankSystem.Api/` (ASP.NET Core Web API composition root)
- Tests:
  - `tests/BankSystem.UnitTests/`
- Mobile:
  - `src/Mobile/BankSystem.Mobile/` (MAUI scaffold; template restore may complete in background)

### Infrastructure/dev files
- `docker-compose.dev.yml` - local SQL Server 2022 + PostgreSQL 16
- `.env.example` - non-secret config template
- `.editorconfig`, `.gitignore`, `Directory.Build.props`, `README.md`

## EF Core configuration (baseline)

- SQL Server context: `BankSystem.Infrastructure.SqlServer.Data.SqlServerDbContext`
  - connection string key: `ConnectionStrings:SqlServer`
  - migrations assembly: `BankSystem.Infrastructure.SqlServer`
- PostgreSQL context: `BankSystem.Infrastructure.PostgreSql.Data.PostgreSqlDbContext`
  - connection string key: `ConnectionStrings:PostgreSql`
  - migrations assembly: `BankSystem.Infrastructure.PostgreSql`
- API registers both contexts via DI in `Program.cs`.

## Local DB ports (docker compose defaults)

- SQL Server: `localhost,14330` (container 1433), DB `BankSystem`
- PostgreSQL: `localhost:54320` (container 5432), DB `banksystem_ledger`

## Verified

- Backend projects created and added to solution.
- Project references follow Clean Architecture dependency direction.
- Backend solution builds (except pending Swashbuckle package restore/add completion at time of writing) / unit test baseline added.
- Docker not started as part of scaffold (requires local Docker runtime).

## Not yet done (next phases)

- Git repository initialization (`git` not detected in PATH in this environment).
- Real domain entities/schemas/migrations (Phase 3).
- Auth/KYC/transaction business logic (Phases 5-8).
- MAUI screens and API integration (Phase 9).

## Notes

- Development connection strings in `appsettings.Development.json` are local-only defaults matching `docker-compose.dev.yml`; do not use in production.
- Do not commit `.env` or real secrets.
- SQL Server is the system of record for identity/account metadata/KYC/audit metadata.
- PostgreSQL is the system of record for financial ledger/transactions.
