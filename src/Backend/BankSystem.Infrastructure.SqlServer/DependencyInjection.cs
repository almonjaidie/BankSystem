using BankSystem.Application.Abstractions.Banking;
using BankSystem.Application.Abstractions.Kyc;
using BankSystem.Application.Abstractions.Security;
using BankSystem.Infrastructure.SqlServer.Data;
using BankSystem.Infrastructure.SqlServer.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace BankSystem.Infrastructure.SqlServer;

public static class DependencyInjection
{
    public static IServiceCollection AddSqlServerInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("SqlServer");
        if (string.IsNullOrWhiteSpace(connectionString))
        {
            throw new InvalidOperationException("Connection string 'SqlServer' is not configured.");
        }

        services.AddDbContext<SqlServerDbContext>(options =>
            options.UseSqlServer(connectionString, sql =>
            {
                sql.MigrationsAssembly(typeof(SqlServerDbContext).Assembly.FullName);
                sql.EnableRetryOnFailure();
            }));

        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<ICustomerService, CustomerService>();
        services.AddScoped<IAccountService, AccountService>();
        services.AddScoped<IBankingTransactionService, BankingTransactionService>();
        services.AddScoped<IKycService, KycService>();
        services.AddScoped<IAdminService, AdminService>();
        return services;
    }
}
