using BankSystem.Application.Abstractions;
using BankSystem.Application.Abstractions.Banking;
using BankSystem.Application.Common;
using BankSystem.Application.Contracts.Customers;
using BankSystem.Domain.Entities;
using BankSystem.Infrastructure.SqlServer.Data;
using Microsoft.EntityFrameworkCore;

namespace BankSystem.Infrastructure.SqlServer.Services;

public sealed class CustomerService(SqlServerDbContext db, IDateTimeProvider clock) : ICustomerService
{
    public async Task<Result<CustomerProfileResponse>> GetMeAsync(Guid userId, CancellationToken ct = default)
    {
        var user = await db.Users.AsNoTracking().FirstOrDefaultAsync(x => x.Id == userId, ct);
        if (user is null) return Result.Failure<CustomerProfileResponse>(Error.NotFound("User", userId.ToString()));

        var customer = await db.Customers.AsNoTracking().FirstOrDefaultAsync(x => x.UserId == userId, ct);
        if (customer is null)
        {
            // Auto-provision minimal customer record for authenticated user.
            var created = new Customer(userId, GenerateCustomerNumber(), user.Email, "User");
            db.Customers.Add(created);
            await db.SaveChangesAsync(ct);
            return Result.Success(ToResponse(created, user.Email));
        }

        return Result.Success(ToResponse(customer, user.Email));
    }

    public async Task<Result<CustomerProfileResponse>> UpdateMeAsync(Guid userId, UpdateCustomerProfileRequest request, CancellationToken ct = default)
    {
        var user = await db.Users.FirstOrDefaultAsync(x => x.Id == userId, ct);
        if (user is null) return Result.Failure<CustomerProfileResponse>(Error.NotFound("User", userId.ToString()));

        var customer = await db.Customers.Include(x => x.Profile).FirstOrDefaultAsync(x => x.UserId == userId, ct);
        if (customer is null)
        {
            customer = new Customer(userId, GenerateCustomerNumber(), request.FirstName.Trim(), request.LastName.Trim());
            db.Customers.Add(customer);
        }
        else
        {
            SetProp(customer, nameof(Customer.FirstName), request.FirstName.Trim());
            SetProp(customer, nameof(Customer.LastName), request.LastName.Trim());
        }

        var profile = customer.Profile;
        if (profile is null)
        {
            profile = new CustomerProfile(customer.Id);
            db.CustomerProfiles.Add(profile);
        }
        SetProp(profile, nameof(CustomerProfile.AddressLine1), request.AddressLine1?.Trim());
        SetProp(profile, nameof(CustomerProfile.City), request.City?.Trim());
        SetProp(profile, nameof(CustomerProfile.CountryCode), request.CountryCode?.Trim());

        if (!string.IsNullOrWhiteSpace(request.PhoneNumber))
            SetProp(user, nameof(User.PhoneNumber), request.PhoneNumber.Trim());

        customer.MarkUpdated(clock.UtcNow);
        await db.SaveChangesAsync(ct);
        return Result.Success(ToResponse(customer, user.Email));
    }

    private static void SetProp<T>(object obj, string name, T value)
    {
        var prop = obj.GetType().GetProperty(name)!;
        prop.SetMethod!.Invoke(obj, [value]);
    }

    private static CustomerProfileResponse ToResponse(Customer c, string? email) =>
        new(c.Id, c.CustomerNumber, c.FirstName, c.LastName, email, c.KycStatus, c.IsActive);

    private static string GenerateCustomerNumber() => $"CUS-{DateTime.UtcNow:yyyyMMddHHmmss}-{Random.Shared.Next(1000,9999)}";
}
