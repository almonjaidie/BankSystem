namespace BankSystem.Infrastructure.Kyc.Didit;

public sealed class DiditOptions
{
    public const string SectionName = "Didit";
    public string BaseUrl { get; set; } = "https://verification.didit.me";
    public string ApiKey { get; set; } = string.Empty;
    public string WebhookSecret { get; set; } = string.Empty;
    public string WorkflowId { get; set; } = string.Empty;
    public string CreateSessionPath { get; set; } = "/v1/sessions/"; // verify against official Didit docs before production
}
