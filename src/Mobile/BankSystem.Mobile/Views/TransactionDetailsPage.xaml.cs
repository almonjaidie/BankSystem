namespace BankSystem.Mobile.Views;

public partial class TransactionDetailsPage : ContentPage
{
    public TransactionDetailsPage() { InitializeComponent(); }
    public TransactionDetailsPage(ReceiptItem r) : this()
    {
        RefLabel.Text = $"Reference: {r.Reference}";
        TypeLabel.Text = $"Type: {r.TypeLabel}";
        StatusLabel.Text = $"Status: {r.StatusLabel}";
        AmountLabel.Text = $"{r.Amount:N2} {r.Currency}";
        DateLabel.Text = $"Date: {r.CreatedAtUtc.ToLocalTime():f}";
        SourceLabel.Text = $"Source Account ID: {r.SourceAccountId}";
        DestLabel.Text = $"Destination Account ID: {r.DestinationAccountId}";
        DescLabel.Text = $"Description: {r.Description}";
    }
}
