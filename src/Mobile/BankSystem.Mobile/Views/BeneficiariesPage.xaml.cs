namespace BankSystem.Mobile.Views;

public partial class BeneficiariesPage : ContentPage
{
    private static readonly List<string> _local = new();
    public BeneficiariesPage() { InitializeComponent(); Render(); }
    private void OnAddClicked(object? sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(NameEntry.Text) || string.IsNullOrWhiteSpace(AccountEntry.Text)) return;
        _local.Insert(0, $"{NameEntry.Text} - {AccountEntry.Text} ({BankEntry.Text})");
        NameEntry.Text = AccountEntry.Text = BankEntry.Text = "";
        Render();
    }
    private void Render() { List.Children.Clear(); foreach (var b in _local) List.Children.Add(new Border { BackgroundColor = Color.FromArgb("#10382A"), Stroke = Color.FromArgb("#21A7F3D0"), Padding=12, StrokeShape=new Microsoft.Maui.Controls.Shapes.RoundRectangle{CornerRadius=12}, Content=new Label{Text=b}}); if (_local.Count==0) List.Children.Add(new Label{Text="No beneficiaries saved locally.", TextColor = Color.FromArgb("#A7BDB2")}); }
}

