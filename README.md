# Bank System

Enterprise-grade, cross-platform digital banking application (in development).

## Status

- **Phase 1 — System Architecture:** approved (`docs/architecture/phase-1-architecture.md`).
- **Phase 2 — Development Environment:** baseline created (solution, Docker dev DBs, EF Core wiring).
- **Phase 3 — Database Development:** baseline entities/configs/SQL scripts/docs created (`docs/database/schema.md`).
- **Phase 4 — Backend API Foundation:** Clean Architecture DI/Swagger/error handling/correlation baseline.
- **Phase 5 — Auth/Security:** register/login/refresh + PBKDF2 hashing + JWT/RBAC baseline.
- **Phase 6 — Customer/Account:** customer profile + account creation/balance read baseline (SQL metadata, PG balance).
- **Phase 7 — Transaction Engine:** PG double-entry deposit/withdraw/transfer posting + idempotency/locking baseline.
- **Phase 8 — Didit KYC:** server-side session/webhook signature+idempotent status update baseline.
- **Phase 9 — MAUI Frontend:** source scaffold (MVVM/services/login-register-dashboard) created; restore/build not verified (disk constraint).
- **Phase 10 — Administration:** admin dashboard/KYC review/audit endpoints baseline.
- **Phase 11 — Testing:** unit tests passing (7/7); DB integration/concurrency/security E2E pending.
- **Phase 12 — Deployment Prep:** runbook/migrations/limitations docs added.

See `docs/deployment/known-limitations.md` for blockers and production gaps.

## Planned Architecture

- **Frontend:** .NET MAUI (C#, XAML, MVVM) — Android, iOS, Windows
- **Backend:** ASP.NET Core Web API (Clean Architecture, REST, JWT/RBAC)
- **Primary DB (system of record):** Microsoft SQL Server (identity, customers, account metadata, KYC metadata, audit/config)
- **Financial DB (system of record):** PostgreSQL (transactions, double-entry ledger, idempotency, reconciliation)
- **KYC Provider:** Didit (server-side integration + verified webhooks)

## Repository Layout

See `docs/architecture/phase-1-architecture.md` for the full structure and ownership rules.

## Local Development (Phase 2 baseline)

### Prerequisites

- .NET SDK 11.0.101+ (current workspace SDK)
- Docker Desktop (for local SQL Server + PostgreSQL)
- Git (recommended; not detected in the current environment)

### Start local databases

```powershell
docker compose -f docker-compose.dev.yml up -d
```

### Build backend

```powershell
dotnet build BankSystem.slnx
```

### Run API (after DBs are running)

```powershell
dotnet run --project src/Backend/BankSystem.Api/BankSystem.Api.csproj
```

## Security Notes

- Do not commit secrets. Use `.env` locally (see `.env.example`) or a secret manager.
- Never expose Didit API keys or webhook secrets to the mobile client.
- Financial balances are authoritative in PostgreSQL; SQL Server stores non-authoritative snapshots/projections.

## License

TBD (project in development).
