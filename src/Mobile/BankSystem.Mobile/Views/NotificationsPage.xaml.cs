namespace BankSystem.Mobile.Views;

public partial class NotificationsPage : ContentPage
{
    public NotificationsPage() { InitializeComponent(); }
    protected override void OnAppearing()
    {
        base.OnAppearing(); List.Children.Clear();
        if (AppSession.RecentReceipts.Count == 0) { List.Children.Add(new Label { Text = "No notifications yet.", TextColor = Color.FromArgb("#A7BDB2") }); return; }
        foreach (var r in AppSession.RecentReceipts.Take(10))
            List.Children.Add(new Border { BackgroundColor = Color.FromArgb("#10382A"), Stroke = Color.FromArgb("#21A7F3D0"), Padding=12, StrokeShape=new Microsoft.Maui.Controls.Shapes.RoundRectangle{CornerRadius=12}, Content=new Label{Text=$"{r.TypeLabel} {r.StatusLabel}: {r.Amount:N2} {r.Currency} ({r.Reference})"} });
    }
}

