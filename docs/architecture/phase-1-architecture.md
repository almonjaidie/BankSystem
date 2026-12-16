# Phase 1 — System Architecture (Approved)

**Project:** Bank System  
**Date:** 2026-12-15  
**Status:** Approved (defaults accepted). No application business logic implemented yet.

## 1. Summary

Bank System is a cross-platform native digital banking application (.NET MAUI for Android/iOS/Windows) backed by an ASP.NET Core Web API. SQL Server is the system of record for identity/customer/account-metadata/KYC/audit data. PostgreSQL is the system of record for financial transactions and the double-entry ledger. Didit provides external KYC verification via server-side API calls and signed webhooks.

## 2. Architecture

```text
MAUI Native App (Android/iOS/Windows)
  MVVM + secure storage + biometric gate
        | HTTPS JSON (JWT, DTOs, Idempotency-Key)
        v
ASP.NET Core Web API (Clean Architecture)
  Controllers -> Application Services -> Domain/Infra
  AuthZ, validation, idempotency, audit, KYC orchestration
        |                                 |
        | EF Core/SQL                     | Npgsql/EF Core
        v                                 v
SQL Server (SoR)                    PostgreSQL (SoR)
Users/customers/accounts meta       Ledger accounts mirror
Roles/permissions/KYC metadata      Transactions + entries (immutable)
Audit/config/outbox                 Idempotency/reconciliation/outbox
        \________________   ________________/
                         \ /
              Background workers (outbox dispatch,
              projection sync, reconciliation)
                          |
                          | signed webhooks / server-side API
                          v
                        Didit
```

## 3. Technology Responsibilities

| Component | Responsibilities | Must not do |
|---|---|---|
| MAUI app | Native UI, UX validation, secure token storage, biometric unlock, API calls | Hold secrets, compute authoritative balances, approve KYC, move money |
| ASP.NET Core API | AuthN/AuthZ, business rules, validation, orchestration, idempotency, audit | Business logic in controllers, expose EF entities, trust client balance/KYC status |
| SQL Server | Identity, customers, account metadata/config, roles/permissions, KYC metadata, admin/audit metadata, integration outbox | Authoritative posted balances/ledger history |
| PostgreSQL | Financial transactions, double-entry entries, ledger balances, idempotency, reconciliation, financial audit/outbox | Store secrets; accept non-authoritative money mutations |
| Didit | Document/face/liveness verification and signed status events | Direct mobile secret usage; frontend-trusted approval |

## 4. Data Ownership & Synchronization

| Domain | Source of truth | Sync rule |
|---|---|---|
| Users/auth/MFA/roles/permissions | SQL Server | No cross-DB money authority |
| Customer/profile/KYC metadata | SQL Server | Updated only by backend/verified webhooks |
| Bank account metadata (number/type/owner/status/limits) | SQL Server | `AccountCreated/Updated` outbox -> PG mirror |
| Posted/available financial balance & ledger | PostgreSQL | SQL Server may keep non-authoritative snapshot updated by idempotent events |
| Transactions/entries/idempotency/reconciliation | PostgreSQL | Immutable ledger; reversals are compensating transactions |
| Audit metadata (system/admin) | SQL Server | Correlation IDs link to PG financial audit |

**Consistency pattern:** no distributed SQL Server/PostgreSQL transaction. Use Transactional Outbox in the writing DB, idempotent consumers (`event_id` dedupe), retries with backoff/dead-letter, and periodic reconciliation. All money commands require `Idempotency-Key`.

## 5. Key Data Flows

### 5.1 Auth (MAUI -> API -> SQL Server)
- Login validates credentials in SQL Server; API issues short-lived JWT access token + rotated refresh token (hashed server-side).
- MAUI stores tokens in platform secure storage; biometric gate for local access.
- Refresh token reuse/expiry forces re-auth.

### 5.2 Account provisioning (SQL Server -> PG)
- SQL Server transaction creates account metadata (`PendingProvisioning`) + outbox event.
- Worker creates PostgreSQL `ledger_accounts` mirror idempotently.
- Account becomes active after mirror confirmation; balance reads use PostgreSQL.

### 5.3 Money movement (MAUI -> API -> PostgreSQL)
- API validates authZ/ownership/status/limits and passes `Idempotency-Key`.
- PostgreSQL transaction locks affected ledger rows (`FOR UPDATE`), checks idempotency, validates funds/limits, writes transaction + balanced debit/credit entries + outbox atomically.
- Worker projects snapshot/audit summary to SQL Server idempotently.

### 5.4 KYC (MAUI -> API -> Didit -> API webhook -> SQL Server)
- Backend creates Didit session server-side (secret in config/secret store).
- MAUI receives only safe session URL/token metadata.
- Didit webhook is signature-verified, replay-protected, idempotently processed; only verified backend outcome updates SQL KYC status.

## 6. Security Model

- HTTPS only; JWT bearer auth + RBAC permissions; MFA (TOTP baseline).
- Password hashing (ASP.NET Identity-compatible strong hasher), account lockout, rate limiting.
- Server-side validation; parameterized EF Core queries; DTO-only API contracts; ProblemDetails errors.
- Secrets in env/secret manager; no secrets in mobile app or git.
- Sensitive data masking/redaction; no logs for passwords/tokens/secrets/raw ID docs.
- Financial controls: decimal(19,4), amount > 0 checks, balanced-entry invariant, row locking, immutable ledger, reversals only, reconciliation/alerts.
- Webhook controls: signature verification, timestamp window, event dedupe.
- Mobile controls: secure storage, biometric where available, session timeout, TLS validation.

## 7. Approved Defaults (Phase 2)

1. **.NET:** .NET 11 (SDK installed in environment). Retarget to .NET 10 LTS/8 LTS if required.
2. **Balance reads:** PostgreSQL authoritative; SQL Server non-authoritative cached snapshot for display.
3. **Account provisioning:** SQL Server metadata first; PostgreSQL mirror via outbox before fully active.
4. **v1 money operations:** internal transfers + simulated deposit/withdraw funding sources; external rails behind future interfaces.
5. **Admin delivery:** same MAUI app with role-based admin shell.
6. **MFA v1:** TOTP authenticator baseline (email OTP optional later).

## 8. Phase 2 Environment Baseline (this phase)

- Solution/projects scaffolded (Clean Architecture backend + MAUI mobile + tests).
- Local dev infrastructure via Docker Compose (SQL Server + PostgreSQL).
- EF Core providers configured (SQL Server + Npgsql) and design-time readiness prepared.
- Source-control baseline files (`.gitignore`, `.editorconfig`, README, env example). Git binary not detected in current PATH; repository init to be completed when Git is available.
