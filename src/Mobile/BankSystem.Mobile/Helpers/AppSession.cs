using BankSystem.Mobile.Models;

namespace BankSystem.Mobile;

public sealed record ReceiptItem(string Reference, string TypeLabel, string StatusLabel, decimal Amount, string Currency, DateTime CreatedAtUtc, string? Description, Guid? SourceAccountId, Guid? DestinationAccountId);

public static class AppSession
{
    public static List<ReceiptItem> RecentReceipts { get; } = new();

    public static void AddReceipt(TransactionReceiptResponse r)
    {
        RecentReceipts.Insert(0, new ReceiptItem(r.ExternalReference, UiFormat.TxType(r.Type), UiFormat.TxStatus(r.Status), r.Amount, r.Currency, r.CreatedAtUtc, r.Description, r.SourceAccountId, r.DestinationAccountId));
        if (RecentReceipts.Count > 20) RecentReceipts.RemoveAt(RecentReceipts.Count - 1);
    }
}
