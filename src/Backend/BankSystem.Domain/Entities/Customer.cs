using BankSystem.Domain.Common;
using BankSystem.Domain.Enums;

namespace BankSystem.Domain.Entities;

public sealed class Customer : BaseEntity
{
    public Guid UserId { get; private set; }
    public string CustomerNumber { get; private set; } = string.Empty;
    public string FirstName { get; private set; } = string.Empty;
    public string LastName { get; private set; } = string.Empty;
    public DateOnly? DateOfBirth { get; private set; }
    public KycStatus KycStatus { get; private set; } = KycStatus.NotStarted;
    public bool IsActive { get; private set; } = true;

    public User? User { get; private set; }
    public CustomerProfile? Profile { get; private set; }
    public ICollection<BankAccount> BankAccounts { get; private set; } = new List<BankAccount>();
    public ICollection<KycVerification> KycVerifications { get; private set; } = new List<KycVerification>();

    private Customer() { }

    public Customer(Guid userId, string customerNumber, string firstName, string lastName, DateOnly? dateOfBirth = null)
    {
        UserId = userId;
        CustomerNumber = customerNumber.Trim();
        FirstName = firstName.Trim();
        LastName = lastName.Trim();
        DateOfBirth = dateOfBirth;
    }
}
