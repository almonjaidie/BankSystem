namespace BankSystem.Mobile.Views;

public partial class SupportPage : ContentPage
{
    public SupportPage() { InitializeComponent(); }
    private void OnSubmitClicked(object? sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(SubjectEntry.Text) || string.IsNullOrWhiteSpace(MessageEditor.Text)) { MessageLabel.Text = "Please enter subject and message."; return; }
        MessageLabel.Text = "Support ticket API is not implemented in the backend yet. Ticket was not submitted.";
    }
}
