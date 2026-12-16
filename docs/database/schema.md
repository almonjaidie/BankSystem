# Database Schema (Phase 3 Baseline)

## Ownership (source of truth)

| Domain | Owner | Notes |
|---|---|---|
| Users, refresh tokens, roles/permissions | SQL Server | AuthN/AuthZ source of record |
| Customers, customer profiles | SQL Server | PII/profile source of record |
| Bank account metadata (number/type/currency/status/limits) | SQL Server | Lifecycle/config source of record |
| KYC verifications + webhook events | SQL Server | Updated only by verified backend/Didit webhook processing |
| Audit logs, system settings, integration outbox | SQL Server | Admin/system audit + cross-DB sync messages |
| Ledger accounts (mirror), transactions, transaction entries | PostgreSQL | **Financial source of record** |
| Idempotency records, processed events, reconciliation, financial audit/outbox | PostgreSQL | Financial integrity/sync support |

**Rule:** SQL Server `AccountBalanceSnapshots` are non-authoritative projections. PostgreSQL ledger entries determine real balances.

## SQL Server tables (core)

- `Users` (PK Id, unique NormalizedEmail) 1..0/1 `Customers`
- `RefreshTokens` (FK UserId -> Users, unique TokenHash)
- `Roles` / `Permissions` / `UserRoles` (join) / `RolePermissions` (join)
- `Customers` (FK UserId -> Users, unique CustomerNumber) 1..1 `CustomerProfiles`
- `BankAccounts` (FK CustomerId -> Customers, unique AccountNumber) 1..0/1 `AccountBalanceSnapshots`
- `KycVerifications` (FK CustomerId -> Customers)
- `KycWebhookEvents` (unique Provider+ProviderEventId for replay/idempotency)
- `AuditLogs`, `OutboxMessages`, `SystemSettings`

## PostgreSQL tables (core)

- `ledger_accounts` (unique BankAccountId, AccountNumber) mirror of SQL Server bank accounts
- `transactions` (unique ExternalReference, amount > 0)
- `transaction_entries` (FK TransactionId, FK LedgerAccountId, amount > 0, **immutable trigger**)
- `idempotency_records` (unique Scope+IdempotencyKey)
- `processed_events` (unique EventId+Processor)
- `financial_outbox_messages`, `reconciliation_records`, `financial_audit_records`
- `vw_ledger_account_balances` view derives balances from posted entries (no mutable balance column).

## Financial invariants

- Money type: `DECIMAL(19,4)` / `NUMERIC(19,4)` only.
- `Amount > 0` on transactions and entries.
- Double-entry required per posted transaction: sum(debits) == sum(credits).
- Entries are immutable (DB trigger blocks UPDATE/DELETE; reversals are new transactions).
- Idempotency key required for money commands; unique per scope.
- Balance checks and posting occur in PostgreSQL transaction with row locks (`SELECT ... FOR UPDATE`) in service layer (Phase 7).

## Cross-DB sync (no distributed ACID)

- SQL Server writes domain change + `OutboxMessages` in same local transaction.
- PostgreSQL writes financial change + `financial_outbox_messages`/idempotency in same local transaction.
- Consumers process idempotently (`processed_events` / unique event IDs), retry with backoff, dead-letter on repeated failure.
- Reconciliation jobs compare SQL snapshot/provisioning state vs PostgreSQL ledger and raise alerts.

## Artifacts

- EF Core entities/configurations: `src/Backend/BankSystem.Domain/Entities/*`, `src/Backend/BankSystem.Infrastructure.SqlServer/Configurations/*`, `src/Backend/BankSystem.Infrastructure.PostgreSql/Configurations/*`
- SQL scripts: `database/sqlserver/scripts/001_initial_schema.sql`, `database/postgresql/scripts/001_initial_schema.sql`
- EF migrations: not generated in this environment because `dotnet-ef` tool is not installed and disk space is constrained; scripts/configurations provide the baseline schema. Generate with `dotnet ef migrations add InitialCreate` when tool is available.
