using BankSystem.Domain.Entities.Ledger;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BankSystem.Infrastructure.PostgreSql.Configurations;

internal sealed class LedgerAccountConfiguration : IEntityTypeConfiguration<LedgerAccount>
{
    public void Configure(EntityTypeBuilder<LedgerAccount> builder)
    {
        builder.ToTable("ledger_accounts");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.AccountNumber).HasMaxLength(32).IsRequired();
        builder.HasIndex(x => x.AccountNumber).IsUnique();
        builder.HasIndex(x => x.BankAccountId).IsUnique();
        builder.Property(x => x.Currency).HasMaxLength(3).IsRequired();
        builder.Property(x => x.Status).HasConversion<int>().IsRequired();
    }
}

internal sealed class TransactionConfiguration : IEntityTypeConfiguration<Transaction>
{
    public void Configure(EntityTypeBuilder<Transaction> builder)
    {
        builder.ToTable("transactions");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.ExternalReference).HasMaxLength(64).IsRequired();
        builder.HasIndex(x => x.ExternalReference).IsUnique();
        builder.Property(x => x.Type).HasConversion<int>().IsRequired();
        builder.Property(x => x.Status).HasConversion<int>().IsRequired();
        builder.Property(x => x.Amount).HasPrecision(19, 4).IsRequired();
        builder.Property(x => x.Currency).HasMaxLength(3).IsRequired();
        builder.Property(x => x.Description).HasMaxLength(500);
        builder.Property(x => x.IdempotencyKey).HasMaxLength(128);
        builder.Property(x => x.FailureReason).HasMaxLength(1000);
        builder.HasIndex(x => new { x.SourceLedgerAccountId, x.CreatedAtUtc });
        builder.HasIndex(x => new { x.DestinationLedgerAccountId, x.CreatedAtUtc });
        builder.HasIndex(x => x.IdempotencyKey);
        builder.ToTable(t => t.HasCheckConstraint("ck_transactions_amount_positive", "\"Amount\" > 0"));
    }
}

internal sealed class TransactionEntryConfiguration : IEntityTypeConfiguration<TransactionEntry>
{
    public void Configure(EntityTypeBuilder<TransactionEntry> builder)
    {
        builder.ToTable("transaction_entries");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Direction).HasConversion<int>().IsRequired();
        builder.Property(x => x.Amount).HasPrecision(19, 4).IsRequired();
        builder.Property(x => x.Currency).HasMaxLength(3).IsRequired();
        builder.Property(x => x.Description).HasMaxLength(500);
        builder.HasIndex(x => x.TransactionId);
        builder.HasIndex(x => new { x.LedgerAccountId, x.CreatedAtUtc });
        builder.HasOne(x => x.Transaction).WithMany(x => x.Entries).HasForeignKey(x => x.TransactionId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(x => x.LedgerAccount).WithMany().HasForeignKey(x => x.LedgerAccountId).OnDelete(DeleteBehavior.Restrict);
        builder.ToTable(t => t.HasCheckConstraint("ck_transaction_entries_amount_positive", "\"Amount\" > 0"));
    }
}

internal sealed class IdempotencyRecordConfiguration : IEntityTypeConfiguration<IdempotencyRecord>
{
    public void Configure(EntityTypeBuilder<IdempotencyRecord> builder)
    {
        builder.ToTable("idempotency_records");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Scope).HasMaxLength(100).IsRequired();
        builder.Property(x => x.IdempotencyKey).HasMaxLength(128).IsRequired();
        builder.Property(x => x.RequestHash).HasMaxLength(128).IsRequired();
        builder.Property(x => x.Status).HasMaxLength(30).IsRequired();
        builder.HasIndex(x => new { x.Scope, x.IdempotencyKey }).IsUnique();
        builder.HasIndex(x => x.ExpiresAtUtc);
    }
}

internal sealed class ProcessedEventConfiguration : IEntityTypeConfiguration<ProcessedEvent>
{
    public void Configure(EntityTypeBuilder<ProcessedEvent> builder)
    {
        builder.ToTable("processed_events");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.EventId).HasMaxLength(128).IsRequired();
        builder.Property(x => x.Processor).HasMaxLength(150).IsRequired();
        builder.HasIndex(x => new { x.EventId, x.Processor }).IsUnique();
    }
}

internal sealed class FinancialOutboxMessageConfiguration : IEntityTypeConfiguration<FinancialOutboxMessage>
{
    public void Configure(EntityTypeBuilder<FinancialOutboxMessage> builder)
    {
        builder.ToTable("financial_outbox_messages");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.EventType).HasMaxLength(200).IsRequired();
        builder.Property(x => x.AggregateType).HasMaxLength(100).IsRequired();
        builder.Property(x => x.AggregateId).HasMaxLength(100).IsRequired();
        builder.Property(x => x.Status).HasMaxLength(30).IsRequired();
        builder.Property(x => x.LastError).HasMaxLength(2000);
        builder.HasIndex(x => new { x.Status, x.OccurredAtUtc });
    }
}

internal sealed class ReconciliationRecordConfiguration : IEntityTypeConfiguration<ReconciliationRecord>
{
    public void Configure(EntityTypeBuilder<ReconciliationRecord> builder)
    {
        builder.ToTable("reconciliation_records");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.ReconciliationType).HasMaxLength(100).IsRequired();
        builder.Property(x => x.ExpectedBalance).HasPrecision(19, 4);
        builder.Property(x => x.ActualBalance).HasPrecision(19, 4);
        builder.Property(x => x.Difference).HasPrecision(19, 4);
        builder.Property(x => x.Status).HasMaxLength(30).IsRequired();
        builder.Property(x => x.Notes).HasMaxLength(2000);
        builder.HasIndex(x => new { x.Status, x.CreatedAtUtc });
    }
}

internal sealed class FinancialAuditRecordConfiguration : IEntityTypeConfiguration<FinancialAuditRecord>
{
    public void Configure(EntityTypeBuilder<FinancialAuditRecord> builder)
    {
        builder.ToTable("financial_audit_records");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Action).HasMaxLength(200).IsRequired();
        builder.Property(x => x.CorrelationId).HasMaxLength(100);
        builder.HasIndex(x => x.TransactionId);
        builder.HasIndex(x => x.CreatedAtUtc);
    }
}
