using BankSystem.Domain.Entities.Ledger;
using Microsoft.EntityFrameworkCore;

namespace BankSystem.Infrastructure.PostgreSql.Data;

/// <summary>
/// PostgreSQL financial system-of-record context.
/// Owns ledger accounts, transactions, double-entry transaction entries, idempotency,
/// reconciliation, and financial outbox/audit records.
/// </summary>
public sealed class PostgreSqlDbContext(DbContextOptions<PostgreSqlDbContext> options) : DbContext(options)
{
    public DbSet<LedgerAccount> LedgerAccounts => Set<LedgerAccount>();
    public DbSet<Transaction> Transactions => Set<Transaction>();
    public DbSet<TransactionEntry> TransactionEntries => Set<TransactionEntry>();
    public DbSet<IdempotencyRecord> IdempotencyRecords => Set<IdempotencyRecord>();
    public DbSet<ProcessedEvent> ProcessedEvents => Set<ProcessedEvent>();
    public DbSet<FinancialOutboxMessage> FinancialOutboxMessages => Set<FinancialOutboxMessage>();
    public DbSet<ReconciliationRecord> ReconciliationRecords => Set<ReconciliationRecord>();
    public DbSet<FinancialAuditRecord> FinancialAuditRecords => Set<FinancialAuditRecord>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(PostgreSqlDbContext).Assembly);
    }
}
