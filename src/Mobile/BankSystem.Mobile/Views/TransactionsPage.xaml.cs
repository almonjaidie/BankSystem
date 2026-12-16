namespace BankSystem.Mobile.Views;

public partial class TransactionsPage : ContentPage
{
    public TransactionsPage() { InitializeComponent(); }
    protected override void OnAppearing() { base.OnAppearing(); LoadLocal(); }
    private void OnRefreshClicked(object? sender, EventArgs e) => LoadLocal();
    private void LoadLocal()
    {
        List.Children.Clear();
        var items = AppSession.RecentReceipts;
        if (items.Count == 0)
        {
            List.Children.Add(new Label { Text = "No receipts in this session yet. Make a transfer/deposit/withdrawal to see a real receipt.", TextColor = Color.FromArgb("#A7BDB2") });
            return;
        }
        foreach (var r in items)
        {
            var btn = new Button { Text = "View details", BackgroundColor = Color.FromArgb("#0B2A20"), TextColor = Color.FromArgb("#F8FAFC"), BorderColor = Color.FromArgb("#21A7F3D0"), BorderWidth = 1 };
            var receipt = r;
            btn.Clicked += async (_, _) => { await Navigation.PushAsync(new TransactionDetailsPage(receipt)); };
            List.Children.Add(new Border
            {
                Stroke = Color.FromArgb("#D1D5DB"), BackgroundColor = Color.FromArgb("#10382A"), Padding = 14,
                StrokeShape = new Microsoft.Maui.Controls.Shapes.RoundRectangle { CornerRadius = 14 },
                Content = new VerticalStackLayout { Spacing = 4, Children = {
                    new Label { Text = $"{r.TypeLabel} â€¢ {r.StatusLabel}", FontAttributes=FontAttributes.Bold },
                    new Label { Text = $"Ref: {r.Reference}" },
                    new Label { Text = $"{r.Amount:N2} {r.Currency}", TextColor = Color.FromArgb("#34D399"), FontAttributes=FontAttributes.Bold },
                    new Label { Text = r.CreatedAtUtc.ToLocalTime().ToString("g"), TextColor = Color.FromArgb("#A7BDB2"), FontSize=12 },
                    btn
                }}
            });
        }
    }
}

