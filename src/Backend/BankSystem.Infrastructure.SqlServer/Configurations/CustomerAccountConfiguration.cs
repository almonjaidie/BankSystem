using BankSystem.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BankSystem.Infrastructure.SqlServer.Configurations;

internal sealed class CustomerConfiguration : IEntityTypeConfiguration<Customer>
{
    public void Configure(EntityTypeBuilder<Customer> builder)
    {
        builder.ToTable("Customers");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.CustomerNumber).HasMaxLength(32).IsRequired();
        builder.HasIndex(x => x.CustomerNumber).IsUnique();
        builder.HasIndex(x => x.UserId).IsUnique();
        builder.Property(x => x.FirstName).HasMaxLength(100).IsRequired();
        builder.Property(x => x.LastName).HasMaxLength(100).IsRequired();
        builder.Property(x => x.KycStatus).HasConversion<int>().IsRequired();
        builder.HasOne(x => x.User).WithOne(x => x.Customer).HasForeignKey<Customer>(x => x.UserId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(x => x.Profile).WithOne(x => x.Customer).HasForeignKey<CustomerProfile>(x => x.CustomerId).OnDelete(DeleteBehavior.Cascade);
    }
}

internal sealed class CustomerProfileConfiguration : IEntityTypeConfiguration<CustomerProfile>
{
    public void Configure(EntityTypeBuilder<CustomerProfile> builder)
    {
        builder.ToTable("CustomerProfiles");
        builder.HasKey(x => x.Id);
        builder.HasIndex(x => x.CustomerId).IsUnique();
        builder.Property(x => x.AddressLine1).HasMaxLength(200);
        builder.Property(x => x.AddressLine2).HasMaxLength(200);
        builder.Property(x => x.City).HasMaxLength(100);
        builder.Property(x => x.State).HasMaxLength(100);
        builder.Property(x => x.PostalCode).HasMaxLength(20);
        builder.Property(x => x.CountryCode).HasMaxLength(3);
        builder.Property(x => x.Nationality).HasMaxLength(100);
    }
}

internal sealed class BankAccountConfiguration : IEntityTypeConfiguration<BankAccount>
{
    public void Configure(EntityTypeBuilder<BankAccount> builder)
    {
        builder.ToTable("BankAccounts");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.AccountNumber).HasMaxLength(32).IsRequired();
        builder.HasIndex(x => x.AccountNumber).IsUnique();
        builder.Property(x => x.AccountType).HasConversion<int>().IsRequired();
        builder.Property(x => x.Status).HasConversion<int>().IsRequired();
        builder.Property(x => x.Currency).HasMaxLength(3).IsRequired();
        builder.Property(x => x.DailyTransferLimit).HasPrecision(19, 4).IsRequired();
        builder.Property(x => x.PerTransactionLimit).HasPrecision(19, 4).IsRequired();
        builder.HasIndex(x => new { x.CustomerId, x.Status });
        builder.HasOne(x => x.Customer).WithMany(x => x.BankAccounts).HasForeignKey(x => x.CustomerId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(x => x.BalanceSnapshot).WithOne(x => x.BankAccount).HasForeignKey<AccountBalanceSnapshot>(x => x.BankAccountId).OnDelete(DeleteBehavior.Cascade);
        builder.ToTable(t =>
        {
            t.HasCheckConstraint("CK_BankAccounts_DailyTransferLimit", "[DailyTransferLimit] >= 0");
            t.HasCheckConstraint("CK_BankAccounts_PerTransactionLimit", "[PerTransactionLimit] >= 0");
        });
    }
}

internal sealed class AccountBalanceSnapshotConfiguration : IEntityTypeConfiguration<AccountBalanceSnapshot>
{
    public void Configure(EntityTypeBuilder<AccountBalanceSnapshot> builder)
    {
        builder.ToTable("AccountBalanceSnapshots");
        builder.HasKey(x => x.Id);
        builder.HasIndex(x => x.BankAccountId).IsUnique();
        builder.Property(x => x.AvailableBalance).HasPrecision(19, 4).IsRequired();
        builder.Property(x => x.LedgerBalance).HasPrecision(19, 4).IsRequired();
        builder.Property(x => x.SourceEventId).HasMaxLength(100);
    }
}
