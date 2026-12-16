using BankSystem.Application.Abstractions;
using BankSystem.Application.Abstractions.Security;
using BankSystem.Infrastructure.Security;
using BankSystem.Infrastructure.Time;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace BankSystem.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddSharedInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddSingleton<IDateTimeProvider, SystemDateTimeProvider>();
        services.AddSingleton<IPasswordHasher, Pbkdf2PasswordHasher>();
        services.AddSingleton<ITokenService, JwtTokenService>();
        var jwtSection = configuration.GetSection(JwtOptions.SectionName);
        services.Configure<JwtOptions>(options =>
        {
            options.Issuer = jwtSection[nameof(JwtOptions.Issuer)] ?? options.Issuer;
            options.Audience = jwtSection[nameof(JwtOptions.Audience)] ?? options.Audience;
            options.SigningKey = jwtSection[nameof(JwtOptions.SigningKey)] ?? options.SigningKey;
            if (int.TryParse(jwtSection[nameof(JwtOptions.AccessTokenMinutes)], out var mins)) options.AccessTokenMinutes = mins;
            if (int.TryParse(jwtSection[nameof(JwtOptions.RefreshTokenDays)], out var days)) options.RefreshTokenDays = days;
        });
        return services;
    }
}
