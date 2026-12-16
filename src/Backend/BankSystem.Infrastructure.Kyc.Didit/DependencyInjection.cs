using BankSystem.Application.Abstractions.Kyc;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace BankSystem.Infrastructure.Kyc.Didit;

public static class DependencyInjection
{
    public static IServiceCollection AddDiditKycInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        var section = configuration.GetSection(DiditOptions.SectionName);
        services.Configure<DiditOptions>(options =>
        {
            options.BaseUrl = section[nameof(DiditOptions.BaseUrl)] ?? options.BaseUrl;
            options.ApiKey = section[nameof(DiditOptions.ApiKey)] ?? options.ApiKey;
            options.WebhookSecret = section[nameof(DiditOptions.WebhookSecret)] ?? options.WebhookSecret;
            options.WorkflowId = section[nameof(DiditOptions.WorkflowId)] ?? options.WorkflowId;
            options.CreateSessionPath = section[nameof(DiditOptions.CreateSessionPath)] ?? options.CreateSessionPath;
        });

        services.AddHttpClient<IDiditClient, DiditClient>((sp, http) =>
        {
            var opts = sp.GetRequiredService<IOptions<DiditOptions>>().Value;
            if (!string.IsNullOrWhiteSpace(opts.BaseUrl))
                http.BaseAddress = new Uri(opts.BaseUrl);
            http.Timeout = TimeSpan.FromSeconds(30);
        });

        return services;
    }
}
