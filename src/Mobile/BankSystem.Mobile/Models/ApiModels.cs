
namespace BankSystem.Mobile.Models;

public record LoginRequest(string Email, string Password, string? DeviceId = null);
public record RefreshRequest(string RefreshToken, string? DeviceId = null);
public record RegisterRequest(string Email, string Password, string FirstName, string LastName, string? PhoneNumber);
public record AuthResponse(string AccessToken, string RefreshToken, DateTime AccessTokenExpiresAtUtc, Guid UserId, string Email, string[] Roles);
public record AccountResponse(Guid AccountId, string AccountNumber, int AccountType, string Currency, int Status, decimal AvailableBalance, decimal LedgerBalance, DateTime? BalanceAsOfUtc);
public record CreateAccountRequest(int AccountType, string Currency = "USD");
public record DepositRequest(Guid AccountId, decimal Amount, string Currency = "USD", string? Description = null, string? IdempotencyKey = null);
public record WithdrawRequest(Guid AccountId, decimal Amount, string Currency = "USD", string? Description = null, string? IdempotencyKey = null);
public record TransferRequest(Guid SourceAccountId, Guid DestinationAccountId, decimal Amount, string Currency = "USD", string? Description = null, string? IdempotencyKey = null);
public record TransactionReceiptResponse(Guid TransactionId, string ExternalReference, int Type, int Status, decimal Amount, string Currency, Guid? SourceAccountId, Guid? DestinationAccountId, DateTime CreatedAtUtc, DateTime? PostedAtUtc, string? Description);
public record KycStatusResponse(Guid? VerificationId, int Status, string? ReasonCode, DateTime? DecidedAtUtc);
public record CreateKycSessionResponse(Guid VerificationId, string Provider, string? ProviderSessionId, string? SessionUrl, int Status);
public record CustomerProfileResponse(Guid CustomerId, string CustomerNumber, string FirstName, string LastName, string? Email, int KycStatus, bool IsActive);
public record UpdateCustomerProfileRequest(string FirstName, string LastName, string? PhoneNumber, string? AddressLine1, string? City, string? CountryCode);
public record Beneficiary(Guid Id, string Name, string BankName, string AccountNumber, string? Nickname);
public record NotificationItem(string Title, string Message, DateTime CreatedAtUtc, string Type);

public static class UiFormat
{
    public static string AccountType(int t) => t switch { 1 => "Savings", 2 => "Current", _ => "Account" };
    public static string AccountStatus(int s) => s switch { 1 => "Pending", 2 => "Active", 3 => "Suspended", 4 => "Closed", _ => "Unknown" };
    public static string TxType(int t) => t switch { 1 => "Deposit", 2 => "Withdrawal", 3 => "Transfer", 4 => "Reversal", 5 => "Fee", 6 => "Adjustment", _ => "Transaction" };
    public static string TxStatus(int s) => s switch { 1 => "Pending", 2 => "Completed", 3 => "Failed", 4 => "Reversed", 5 => "Disputed", _ => "Unknown" };
    public static string KycStatus(int s) => s switch { 1 => "Not Started", 2 => "Pending Session", 3 => "In Review", 4 => "Approved", 5 => "Rejected", 6 => "Failed", 7 => "Expired", 8 => "Manual Review", _ => "Unknown" };
}
