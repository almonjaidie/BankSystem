
using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using BankSystem.Mobile.Models;
using BankSystem.Mobile.Services.Interfaces;

namespace BankSystem.Mobile.Services;

public sealed class ApiClient(HttpClient http, ITokenStore tokenStore)
{
    private readonly SemaphoreSlim refreshLock = new(1, 1);

    public async Task<T?> GetAsync<T>(string path, CancellationToken ct = default)
    {
        using var resp = await SendWithRefreshAsync(
            () => new HttpRequestMessage(HttpMethod.Get, path),
            allowRefresh: true,
            ct);

        return await ReadAsync<T>(resp, ct);
    }

    public async Task<TRes?> PostAsync<TReq, TRes>(
        string path,
        TReq body,
        string? idempotencyKey = null,
        CancellationToken ct = default)
    {
        using var resp = await SendWithRefreshAsync(() =>
        {
            var req = new HttpRequestMessage(HttpMethod.Post, path)
            {
                Content = JsonContent.Create(body)
            };

            if (!string.IsNullOrWhiteSpace(idempotencyKey))
                req.Headers.TryAddWithoutValidation("Idempotency-Key", idempotencyKey);

            return req;
        },
        allowRefresh: !IsAuthEndpoint(path),
        ct);

        return await ReadAsync<TRes>(resp, ct);
    }

    public async Task<TRes?> PutAsync<TReq, TRes>(
        string path,
        TReq body,
        CancellationToken ct = default)
    {
        using var resp = await SendWithRefreshAsync(
            () => new HttpRequestMessage(HttpMethod.Put, path)
            {
                Content = JsonContent.Create(body)
            },
            allowRefresh: true,
            ct);

        return await ReadAsync<TRes>(resp, ct);
    }

    private async Task<HttpResponseMessage> SendWithRefreshAsync(
        Func<HttpRequestMessage> requestFactory,
        bool allowRefresh,
        CancellationToken ct)
    {
        using var request = requestFactory();

        await AddAuthAsync(request);

        var usedToken = request.Headers.Authorization?.Parameter;

        var response = await http.SendAsync(request, ct);

        if (response.StatusCode != HttpStatusCode.Unauthorized ||
            !allowRefresh ||
            string.IsNullOrWhiteSpace(usedToken))
        {
            return response;
        }

        var refreshed = await RefreshAccessTokenAsync(usedToken, ct);

        if (!refreshed)
            return response;

        response.Dispose();

        using var retryRequest = requestFactory();
        await AddAuthAsync(retryRequest);

        return await http.SendAsync(retryRequest, ct);
    }

    private async Task<bool> RefreshAccessTokenAsync(
        string usedToken,
        CancellationToken ct)
    {
        await refreshLock.WaitAsync(ct);

        try
        {
            var currentToken = await tokenStore.GetAccessTokenAsync();

            // Another request may already have refreshed the token.
            if (!string.IsNullOrWhiteSpace(currentToken) &&
                !string.Equals(currentToken, usedToken, StringComparison.Ordinal))
            {
                return true;
            }

            var refreshToken = await tokenStore.GetRefreshTokenAsync();

            if (string.IsNullOrWhiteSpace(refreshToken))
                return false;

            var refreshRequest = new RefreshRequest(refreshToken);

            using var request = new HttpRequestMessage(
                HttpMethod.Post,
                "api/v1/auth/refresh")
            {
                Content = JsonContent.Create(refreshRequest)
            };

            // Call refresh directly, without using the normal retry mechanism.
            using var response = await http.SendAsync(request, ct);

            if (!response.IsSuccessStatusCode)
            {
                if (response.StatusCode == HttpStatusCode.Unauthorized ||
                    response.StatusCode == HttpStatusCode.BadRequest)
                {
                    await tokenStore.ClearAsync();
                }

                return false;
            }

            var authResponse =
                await response.Content.ReadFromJsonAsync<AuthResponse>(
                    cancellationToken: ct);

            if (authResponse is null ||
                string.IsNullOrWhiteSpace(authResponse.AccessToken) ||
                string.IsNullOrWhiteSpace(authResponse.RefreshToken))
            {
                return false;
            }

            // Save BOTH tokens because the backend may rotate refresh tokens.
            await tokenStore.SetAsync(
                authResponse.AccessToken,
                authResponse.RefreshToken);

            return true;
        }
        finally
        {
            refreshLock.Release();
        }
    }

    private async Task AddAuthAsync(HttpRequestMessage req)
    {
        var token = await tokenStore.GetAccessTokenAsync();

        if (!string.IsNullOrWhiteSpace(token))
        {
            req.Headers.Authorization =
                new AuthenticationHeaderValue("Bearer", token);
        }
    }

    private static bool IsAuthEndpoint(string path)
    {
        var normalized = path.TrimStart('/');

        return normalized.StartsWith(
            "api/v1/auth/",
            StringComparison.OrdinalIgnoreCase);
    }

    private static async Task<T?> ReadAsync<T>(
        HttpResponseMessage resp,
        CancellationToken ct)
    {
        var text = await resp.Content.ReadAsStringAsync(ct);

        if (!resp.IsSuccessStatusCode)
        {
            throw new InvalidOperationException(
                ExtractMessage(text, resp.StatusCode.ToString()));
        }

        if (string.IsNullOrWhiteSpace(text))
            return default;

        return JsonSerializer.Deserialize<T>(
            text,
            new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });
    }

    private static string ExtractMessage(string body, string fallback)
    {
        try
        {
            using var doc = JsonDocument.Parse(body);

            if (doc.RootElement.TryGetProperty("detail", out var d) &&
                d.ValueKind == JsonValueKind.String)
                return d.GetString() ?? fallback;

            if (doc.RootElement.TryGetProperty("title", out var t) &&
                t.ValueKind == JsonValueKind.String)
                return t.GetString() ?? fallback;

            if (doc.RootElement.TryGetProperty("message", out var m) &&
                m.ValueKind == JsonValueKind.String)
                return m.GetString() ?? fallback;
        }
        catch
        {
        }

        return string.IsNullOrWhiteSpace(body) ? fallback : body;
    }
}
