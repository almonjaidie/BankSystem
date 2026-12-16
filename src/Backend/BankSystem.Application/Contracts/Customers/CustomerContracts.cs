using BankSystem.Domain.Enums;

namespace BankSystem.Application.Contracts.Customers;

public sealed record CustomerProfileResponse(Guid CustomerId, string CustomerNumber, string FirstName, string LastName, string? Email, KycStatus KycStatus, bool IsActive);
public sealed record UpdateCustomerProfileRequest(string FirstName, string LastName, string? PhoneNumber, string? AddressLine1, string? City, string? CountryCode);
