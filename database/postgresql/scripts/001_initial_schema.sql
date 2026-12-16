-- Bank System - PostgreSQL initial schema (Phase 3 baseline)
-- Financial system of record: ledger accounts, transactions, double-entry entries, idempotency, reconciliation, outbox.
-- Amounts use NUMERIC(19,4). No floating point money types.

CREATE TABLE IF NOT EXISTS ledger_accounts (
    "Id" UUID PRIMARY KEY,
    "BankAccountId" UUID NOT NULL,
    "AccountNumber" VARCHAR(32) NOT NULL,
    "Currency" VARCHAR(3) NOT NULL,
    "Status" INT NOT NULL,
    "CreatedAtUtc" TIMESTAMPTZ NOT NULL,
    "UpdatedAtUtc" TIMESTAMPTZ NULL
);
CREATE UNIQUE INDEX IF NOT EXISTS ux_ledger_accounts_bank_account_id ON ledger_accounts("BankAccountId");
CREATE UNIQUE INDEX IF NOT EXISTS ux_ledger_accounts_account_number ON ledger_accounts("AccountNumber");

CREATE TABLE IF NOT EXISTS transactions (
    "Id" UUID PRIMARY KEY,
    "ExternalReference" VARCHAR(64) NOT NULL,
    "Type" INT NOT NULL,
    "Status" INT NOT NULL,
    "SourceLedgerAccountId" UUID NULL,
    "DestinationLedgerAccountId" UUID NULL,
    "Amount" NUMERIC(19,4) NOT NULL,
    "Currency" VARCHAR(3) NOT NULL,
    "Description" VARCHAR(500) NULL,
    "IdempotencyKey" VARCHAR(128) NULL,
    "RequestedByUserId" UUID NULL,
    "PostedAtUtc" TIMESTAMPTZ NULL,
    "FailureReason" VARCHAR(1000) NULL,
    "ReversalOfTransactionId" UUID NULL,
    "CreatedAtUtc" TIMESTAMPTZ NOT NULL,
    "UpdatedAtUtc" TIMESTAMPTZ NULL,
    CONSTRAINT ck_transactions_amount_positive CHECK ("Amount" > 0)
);
CREATE UNIQUE INDEX IF NOT EXISTS ux_transactions_external_reference ON transactions("ExternalReference");
CREATE INDEX IF NOT EXISTS ix_transactions_source_created ON transactions("SourceLedgerAccountId", "CreatedAtUtc");
CREATE INDEX IF NOT EXISTS ix_transactions_destination_created ON transactions("DestinationLedgerAccountId", "CreatedAtUtc");
CREATE INDEX IF NOT EXISTS ix_transactions_idempotency_key ON transactions("IdempotencyKey");

CREATE TABLE IF NOT EXISTS transaction_entries (
    "Id" UUID PRIMARY KEY,
    "TransactionId" UUID NOT NULL REFERENCES transactions("Id"),
    "LedgerAccountId" UUID NOT NULL REFERENCES ledger_accounts("Id"),
    "Direction" INT NOT NULL, -- 1=Debit, 2=Credit
    "Amount" NUMERIC(19,4) NOT NULL,
    "Currency" VARCHAR(3) NOT NULL,
    "Description" VARCHAR(500) NULL,
    "CreatedAtUtc" TIMESTAMPTZ NOT NULL,
    "UpdatedAtUtc" TIMESTAMPTZ NULL,
    CONSTRAINT ck_transaction_entries_amount_positive CHECK ("Amount" > 0)
);
CREATE INDEX IF NOT EXISTS ix_transaction_entries_transaction_id ON transaction_entries("TransactionId");
CREATE INDEX IF NOT EXISTS ix_transaction_entries_account_created ON transaction_entries("LedgerAccountId", "CreatedAtUtc");

-- Immutability guard: posted ledger entries must never be updated/deleted.
CREATE OR REPLACE FUNCTION prevent_transaction_entry_mutation() RETURNS trigger AS $$
BEGIN
    RAISE EXCEPTION 'transaction_entries are immutable; create a reversal transaction instead';
END;
$$ LANGUAGE plpgsql;

DROP TRIGGER IF EXISTS trg_transaction_entries_no_update ON transaction_entries;
CREATE TRIGGER trg_transaction_entries_no_update
BEFORE UPDATE OR DELETE ON transaction_entries
FOR EACH ROW EXECUTE FUNCTION prevent_transaction_entry_mutation();

CREATE TABLE IF NOT EXISTS idempotency_records (
    "Id" UUID PRIMARY KEY,
    "Scope" VARCHAR(100) NOT NULL,
    "IdempotencyKey" VARCHAR(128) NOT NULL,
    "RequestHash" VARCHAR(128) NOT NULL,
    "ResponseSnapshotJson" TEXT NULL,
    "Status" VARCHAR(30) NOT NULL,
    "TransactionId" UUID NULL,
    "ExpiresAtUtc" TIMESTAMPTZ NOT NULL,
    "CreatedAtUtc" TIMESTAMPTZ NOT NULL,
    "UpdatedAtUtc" TIMESTAMPTZ NULL
);
CREATE UNIQUE INDEX IF NOT EXISTS ux_idempotency_scope_key ON idempotency_records("Scope", "IdempotencyKey");
CREATE INDEX IF NOT EXISTS ix_idempotency_expires_at ON idempotency_records("ExpiresAtUtc");

CREATE TABLE IF NOT EXISTS processed_events (
    "Id" UUID PRIMARY KEY,
    "EventId" VARCHAR(128) NOT NULL,
    "Processor" VARCHAR(150) NOT NULL,
    "ProcessedAtUtc" TIMESTAMPTZ NOT NULL
);
CREATE UNIQUE INDEX IF NOT EXISTS ux_processed_events_event_processor ON processed_events("EventId", "Processor");

CREATE TABLE IF NOT EXISTS financial_outbox_messages (
    "Id" UUID PRIMARY KEY,
    "EventType" VARCHAR(200) NOT NULL,
    "AggregateType" VARCHAR(100) NOT NULL,
    "AggregateId" VARCHAR(100) NOT NULL,
    "PayloadJson" TEXT NOT NULL,
    "OccurredAtUtc" TIMESTAMPTZ NOT NULL,
    "DispatchedAtUtc" TIMESTAMPTZ NULL,
    "AttemptCount" INT NOT NULL DEFAULT 0,
    "LastError" VARCHAR(2000) NULL,
    "Status" VARCHAR(30) NOT NULL,
    "CreatedAtUtc" TIMESTAMPTZ NOT NULL,
    "UpdatedAtUtc" TIMESTAMPTZ NULL
);
CREATE INDEX IF NOT EXISTS ix_financial_outbox_status_occurred ON financial_outbox_messages("Status", "OccurredAtUtc");

CREATE TABLE IF NOT EXISTS reconciliation_records (
    "Id" UUID PRIMARY KEY,
    "LedgerAccountId" UUID NULL,
    "ReconciliationType" VARCHAR(100) NOT NULL,
    "ExpectedBalance" NUMERIC(19,4) NULL,
    "ActualBalance" NUMERIC(19,4) NULL,
    "Difference" NUMERIC(19,4) NULL,
    "Status" VARCHAR(30) NOT NULL,
    "Notes" VARCHAR(2000) NULL,
    "CreatedAtUtc" TIMESTAMPTZ NOT NULL,
    "UpdatedAtUtc" TIMESTAMPTZ NULL
);
CREATE INDEX IF NOT EXISTS ix_reconciliation_status_created ON reconciliation_records("Status", "CreatedAtUtc");

CREATE TABLE IF NOT EXISTS financial_audit_records (
    "Id" UUID PRIMARY KEY,
    "TransactionId" UUID NULL,
    "ActorUserId" UUID NULL,
    "Action" VARCHAR(200) NOT NULL,
    "CorrelationId" VARCHAR(100) NULL,
    "MetadataJson" TEXT NULL,
    "CreatedAtUtc" TIMESTAMPTZ NOT NULL,
    "UpdatedAtUtc" TIMESTAMPTZ NULL
);
CREATE INDEX IF NOT EXISTS ix_financial_audit_transaction_id ON financial_audit_records("TransactionId");
CREATE INDEX IF NOT EXISTS ix_financial_audit_created ON financial_audit_records("CreatedAtUtc");

-- Balance view (derived, never stored as authoritative mutable money field)
CREATE OR REPLACE VIEW vw_ledger_account_balances AS
SELECT
    la."Id" AS "LedgerAccountId",
    la."BankAccountId",
    la."AccountNumber",
    la."Currency",
    COALESCE(SUM(CASE WHEN te."Direction" = 2 THEN te."Amount" ELSE 0 END), 0)
      - COALESCE(SUM(CASE WHEN te."Direction" = 1 THEN te."Amount" ELSE 0 END), 0) AS "LedgerBalance"
FROM ledger_accounts la
LEFT JOIN transaction_entries te ON te."LedgerAccountId" = la."Id"
GROUP BY la."Id", la."BankAccountId", la."AccountNumber", la."Currency";
