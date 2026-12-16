using BankSystem.Application.Abstractions.Banking;
using BankSystem.Infrastructure.PostgreSql.Data;
using BankSystem.Infrastructure.PostgreSql.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace BankSystem.Infrastructure.PostgreSql;

public static class DependencyInjection
{
    public static IServiceCollection AddPostgreSqlInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("PostgreSql");
        if (string.IsNullOrWhiteSpace(connectionString))
        {
            throw new InvalidOperationException("Connection string 'PostgreSql' is not configured.");
        }

        services.AddDbContext<PostgreSqlDbContext>(options =>
            options.UseNpgsql(connectionString, npgsql =>
            {
                npgsql.MigrationsAssembly(typeof(PostgreSqlDbContext).Assembly.FullName);
                npgsql.EnableRetryOnFailure();
            }));

        services.AddScoped<ILedgerService, LedgerService>();
        services.AddScoped<ITransactionPostingService, LedgerTransactionPostingService>();
        services.AddScoped<IFinancialStatsService, FinancialStatsService>();
        return services;
    }
}
