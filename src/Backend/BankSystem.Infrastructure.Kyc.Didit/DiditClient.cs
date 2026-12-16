using System.Net.Http.Json;
using System.Text.Json;
using BankSystem.Application.Abstractions.Kyc;
using Microsoft.Extensions.Options;

namespace BankSystem.Infrastructure.Kyc.Didit;

public sealed class DiditClient(HttpClient http, IOptions<DiditOptions> options) : IDiditClient
{
    private readonly DiditOptions _options = options.Value;

    public async Task<DiditSessionResult> CreateSessionAsync(Guid customerId, string customerNumber, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(_options.ApiKey))
            throw new InvalidOperationException("Didit API key is not configured.");

        using var req = new HttpRequestMessage(HttpMethod.Post, _options.CreateSessionPath);
        req.Headers.TryAddWithoutValidation("Authorization", $"Bearer {_options.ApiKey}");
        req.Content = JsonContent.Create(new
        {
            workflow_id = _options.WorkflowId,
            vendor_data = customerId.ToString(),
            reference = customerNumber
        });

        using var resp = await http.SendAsync(req, ct);
        var body = await resp.Content.ReadAsStringAsync(ct);
        if (!resp.IsSuccessStatusCode)
            throw new InvalidOperationException($"Didit session creation failed ({(int)resp.StatusCode}).");

        using var doc = JsonDocument.Parse(body);
        var root = doc.RootElement;
        var sessionId = root.TryGetProperty("session_id", out var sid) ? sid.GetString()
            : root.TryGetProperty("id", out var id) ? id.GetString() : null;
        var url = root.TryGetProperty("url", out var u) ? u.GetString()
            : root.TryGetProperty("session_url", out var su) ? su.GetString() : null;

        return new DiditSessionResult(sessionId ?? string.Empty, url, body);
    }
}
