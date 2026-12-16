using BankSystem.Domain.Common;

namespace BankSystem.Domain.Entities;

public sealed class CustomerProfile : BaseEntity
{
    public Guid CustomerId { get; private set; }
    public string? AddressLine1 { get; private set; }
    public string? AddressLine2 { get; private set; }
    public string? City { get; private set; }
    public string? State { get; private set; }
    public string? PostalCode { get; private set; }
    public string? CountryCode { get; private set; }
    public string? Nationality { get; private set; }

    public Customer? Customer { get; private set; }

    private CustomerProfile() { }

    public CustomerProfile(Guid customerId)
    {
        CustomerId = customerId;
    }
}
