using BankSystem.Application.Common;
using BankSystem.Application.Contracts.Customers;

namespace BankSystem.Application.Abstractions.Banking;

public interface ICustomerService
{
    Task<Result<CustomerProfileResponse>> GetMeAsync(Guid userId, CancellationToken ct = default);
    Task<Result<CustomerProfileResponse>> UpdateMeAsync(Guid userId, UpdateCustomerProfileRequest request, CancellationToken ct = default);
}
