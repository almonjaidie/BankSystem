using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using BankSystem.Application.Abstractions;
using BankSystem.Application.Abstractions.Kyc;
using BankSystem.Application.Common;
using BankSystem.Application.Contracts.Kyc;
using BankSystem.Domain.Entities;
using BankSystem.Domain.Enums;
using BankSystem.Infrastructure.Kyc.Didit;
using BankSystem.Infrastructure.SqlServer.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace BankSystem.Infrastructure.SqlServer.Services;

public sealed class KycService(SqlServerDbContext db, IDiditClient didit, IDateTimeProvider clock, IOptions<DiditOptions> options) : IKycService
{
    private readonly DiditOptions _options = options.Value;

    public async Task<Result<CreateKycSessionResponse>> CreateSessionAsync(Guid userId, CancellationToken ct = default)
    {
        var customer = await db.Customers.FirstOrDefaultAsync(x => x.UserId == userId, ct);
        if (customer is null) return Result.Failure<CreateKycSessionResponse>(Error.NotFound("Customer", userId.ToString()));

        var verification = new KycVerification(customer.Id, null, _options.WorkflowId);
        db.KycVerifications.Add(verification);
        await db.SaveChangesAsync(ct);

        try
        {
            var session = await didit.CreateSessionAsync(customer.Id, customer.CustomerNumber, ct);
            typeof(KycVerification).GetProperty(nameof(KycVerification.ProviderSessionId))!.SetMethod!.Invoke(verification, [session.SessionId]);
            typeof(KycVerification).GetProperty(nameof(KycVerification.Status))!.SetMethod!.Invoke(verification, [KycStatus.InReview]);
            typeof(KycVerification).GetProperty(nameof(KycVerification.SubmittedAtUtc))!.SetMethod!.Invoke(verification, [clock.UtcNow]);
            customer.GetType().GetProperty(nameof(Customer.KycStatus))!.SetMethod!.Invoke(customer, [KycStatus.InReview]);
            await db.SaveChangesAsync(ct);
            return Result.Success(new CreateKycSessionResponse(verification.Id, "Didit", session.SessionId, session.SessionUrl, KycStatus.InReview));
        }
        catch (Exception ex)
        {
            typeof(KycVerification).GetProperty(nameof(KycVerification.Status))!.SetMethod!.Invoke(verification, [KycStatus.Failed]);
            typeof(KycVerification).GetProperty(nameof(KycVerification.FailureReason))!.SetMethod!.Invoke(verification, [ex.Message]);
            await db.SaveChangesAsync(ct);
            return Result.Failure<CreateKycSessionResponse>(Error.Unexpected("Failed to create KYC session."));
        }
    }

    public async Task<Result<KycStatusResponse>> GetMyStatusAsync(Guid userId, CancellationToken ct = default)
    {
        var customer = await db.Customers.AsNoTracking().FirstOrDefaultAsync(x => x.UserId == userId, ct);
        if (customer is null) return Result.Failure<KycStatusResponse>(Error.NotFound("Customer", userId.ToString()));

        var latest = await db.KycVerifications.AsNoTracking()
            .Where(x => x.CustomerId == customer.Id)
            .OrderByDescending(x => x.CreatedAtUtc)
            .FirstOrDefaultAsync(ct);

        return Result.Success(new KycStatusResponse(latest?.Id, latest?.Status ?? customer.KycStatus, latest?.ReasonCode, latest?.DecidedAtUtc));
    }

    public async Task<Result<KycWebhookProcessResult>> ProcessDiditWebhookAsync(string rawBody, string? signatureHeader, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(rawBody))
            return Result.Failure<KycWebhookProcessResult>(Error.Validation("Webhook body is required."));

        var signatureValid = VerifySignature(rawBody, signatureHeader);
        var payloadHash = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(rawBody)));
        var parsed = ParsePayload(rawBody);

        var existing = await db.KycWebhookEvents.FirstOrDefaultAsync(x => x.Provider == "Didit" && x.ProviderEventId == parsed.EventId, ct);
        if (existing is not null)
            return Result.Success(new KycWebhookProcessResult(true, "Duplicate event ignored."));

        var evt = new KycWebhookEvent(parsed.EventId, parsed.SessionId, signatureValid, payloadHash, rawBody);
        db.KycWebhookEvents.Add(evt);
        await db.SaveChangesAsync(ct);

        if (!signatureValid)
        {
            typeof(KycWebhookEvent).GetProperty(nameof(KycWebhookEvent.ProcessingError))!.SetMethod!.Invoke(evt, ["Invalid signature."]);
            await db.SaveChangesAsync(ct);
            return Result.Failure<KycWebhookProcessResult>(Error.Unauthorized("Invalid webhook signature."));
        }

        if (string.IsNullOrWhiteSpace(parsed.SessionId))
        {
            typeof(KycWebhookEvent).GetProperty(nameof(KycWebhookEvent.ProcessingError))!.SetMethod!.Invoke(evt, ["Missing session_id."]);
            await db.SaveChangesAsync(ct);
            return Result.Failure<KycWebhookProcessResult>(Error.Validation("Webhook missing session id."));
        }

        var verification = await db.KycVerifications.Include(x => x.Customer)
            .FirstOrDefaultAsync(x => x.ProviderSessionId == parsed.SessionId, ct);
        if (verification is null)
        {
            typeof(KycWebhookEvent).GetProperty(nameof(KycWebhookEvent.ProcessingError))!.SetMethod!.Invoke(evt, ["Unknown session."]);
            await db.SaveChangesAsync(ct);
            return Result.Success(new KycWebhookProcessResult(true, "Unknown session ignored."));
        }

        var newStatus = MapStatus(parsed.Status);
        typeof(KycVerification).GetProperty(nameof(KycVerification.Status))!.SetMethod!.Invoke(verification, [newStatus]);
        typeof(KycVerification).GetProperty(nameof(KycVerification.LastProviderEventId))!.SetMethod!.Invoke(verification, [parsed.EventId]);
        typeof(KycVerification).GetProperty(nameof(KycVerification.ReasonCode))!.SetMethod!.Invoke(verification, [parsed.Status]);
        if (newStatus is KycStatus.Approved or KycStatus.Rejected or KycStatus.Failed or KycStatus.Expired)
            typeof(KycVerification).GetProperty(nameof(KycVerification.DecidedAtUtc))!.SetMethod!.Invoke(verification, [clock.UtcNow]);

        if (verification.Customer is not null)
            verification.Customer.GetType().GetProperty(nameof(Customer.KycStatus))!.SetMethod!.Invoke(verification.Customer, [newStatus]);

        typeof(KycWebhookEvent).GetProperty(nameof(KycWebhookEvent.ProcessedAtUtc))!.SetMethod!.Invoke(evt, [clock.UtcNow]);
        db.OutboxMessages.Add(new OutboxMessage("kyc.status-changed", "KycVerification", verification.Id.ToString(),
            JsonSerializer.Serialize(new { verificationId = verification.Id, customerId = verification.CustomerId, status = newStatus.ToString(), sessionId = parsed.SessionId, eventId = parsed.EventId })));

        await db.SaveChangesAsync(ct);
        return Result.Success(new KycWebhookProcessResult(true, "Webhook processed."));
    }

    private bool VerifySignature(string rawBody, string? signatureHeader)
    {
        if (string.IsNullOrWhiteSpace(_options.WebhookSecret) || string.IsNullOrWhiteSpace(signatureHeader)) return false;
        var secret = Encoding.UTF8.GetBytes(_options.WebhookSecret);
        var payload = Encoding.UTF8.GetBytes(rawBody);
        var hash = HMACSHA256.HashData(secret, payload);
        var expectedHex = Convert.ToHexString(hash).ToLowerInvariant();
        var expectedBase64 = Convert.ToBase64String(hash);
        var provided = signatureHeader.Trim();
        return FixedEquals(provided, expectedHex) || FixedEquals(provided, expectedBase64) || FixedEquals(provided, $"sha256={expectedHex}");
    }

    private static bool FixedEquals(string a, string b)
    {
        var ba = Encoding.UTF8.GetBytes(a);
        var bb = Encoding.UTF8.GetBytes(b);
        return ba.Length == bb.Length && CryptographicOperations.FixedTimeEquals(ba, bb);
    }

    private static (string EventId, string? SessionId, string? Status) ParsePayload(string rawBody)
    {
        using var doc = JsonDocument.Parse(rawBody);
        var root = doc.RootElement;
        string? Get(params string[] names)
        {
            foreach (var n in names)
                if (root.TryGetProperty(n, out var v) && v.ValueKind == JsonValueKind.String) return v.GetString();
            return null;
        }
        var sessionId = Get("session_id", "sessionId");
        var status = Get("status", "verification_status");
        var eventId = Get("event_id", "id", "eventId") ?? $"evt_{Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(rawBody + "|" + sessionId + "|" + status)))[..24]}";
        return (eventId, sessionId, status);
    }

    private static KycStatus MapStatus(string? status)
    {
        return (status ?? string.Empty).Trim().ToLowerInvariant() switch
        {
            "approved" or "verified" or "completed" => KycStatus.Approved,
            "declined" or "rejected" => KycStatus.Rejected,
            "failed" => KycStatus.Failed,
            "expired" => KycStatus.Expired,
            "in_review" or "pending" or "review" => KycStatus.InReview,
            "manual_review" or "needs_review" => KycStatus.ManualReviewRequired,
            _ => KycStatus.InReview
        };
    }
}
