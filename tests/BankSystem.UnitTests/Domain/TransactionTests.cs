using BankSystem.Domain.Entities.Ledger;
using BankSystem.Domain.Enums;

namespace BankSystem.UnitTests.Domain;

public class TransactionTests
{
    [Fact]
    public void MarkCompleted_Sets_Status_And_PostedAt()
    {
        var tx = new Transaction("TX-1", TransactionType.Transfer, 100m, "USD", "test", "k1", Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid());
        var now = DateTime.UtcNow;

        tx.MarkCompleted(now);

        Assert.Equal(TransactionStatus.Completed, tx.Status);
        Assert.Equal(now, tx.PostedAtUtc);
    }

    [Fact]
    public void IdempotencyRecord_MarkCompleted_Stores_TransactionId()
    {
        var rec = new IdempotencyRecord("transfer", "key1", "hash", DateTime.UtcNow.AddDays(1));
        var txId = Guid.NewGuid();

        rec.MarkCompleted(txId, "{\"ok\":true}");

        Assert.Equal("Completed", rec.Status);
        Assert.Equal(txId, rec.TransactionId);
    }
}
