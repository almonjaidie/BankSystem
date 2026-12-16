using BankSystem.Mobile.Models;

namespace BankSystem.Mobile.Services;

public sealed class BankingService(ApiClient api)
{
    public Task<AccountResponse[]?> GetAccountsAsync() => api.GetAsync<AccountResponse[]>("api/v1/accounts");
    public Task<AccountResponse?> CreateAccountAsync(int accountType, string currency = "USD") => api.PostAsync<CreateAccountRequest, AccountResponse>("api/v1/accounts", new CreateAccountRequest(accountType, currency));
    public Task<TransactionReceiptResponse?> DepositAsync(Guid accountId, decimal amount, string? description = null) =>
        api.PostAsync<DepositRequest, TransactionReceiptResponse>("api/v1/transactions/deposits", new DepositRequest(accountId, amount, "USD", description ?? "Deposit", Guid.NewGuid().ToString("N")), Guid.NewGuid().ToString("N"));
    public Task<TransactionReceiptResponse?> WithdrawAsync(Guid accountId, decimal amount, string? description = null) =>
        api.PostAsync<WithdrawRequest, TransactionReceiptResponse>("api/v1/transactions/withdrawals", new WithdrawRequest(accountId, amount, "USD", description ?? "Withdrawal", Guid.NewGuid().ToString("N")), Guid.NewGuid().ToString("N"));
    public Task<TransactionReceiptResponse?> TransferAsync(Guid source, Guid dest, decimal amount, string? description = null) =>
        api.PostAsync<TransferRequest, TransactionReceiptResponse>("api/v1/transactions/transfers", new TransferRequest(source, dest, amount, "USD", description ?? "Transfer", Guid.NewGuid().ToString("N")), Guid.NewGuid().ToString("N"));
    public Task<KycStatusResponse?> GetKycStatusAsync() => api.GetAsync<KycStatusResponse>("api/v1/kyc/status");
    public Task<CreateKycSessionResponse?> CreateKycSessionAsync() => api.PostAsync<object, CreateKycSessionResponse>("api/v1/kyc/sessions", new { });
    public Task<CustomerProfileResponse?> GetProfileAsync() => api.GetAsync<CustomerProfileResponse>("api/v1/customers/me");
    public Task<CustomerProfileResponse?> UpdateProfileAsync(UpdateCustomerProfileRequest request) => api.PutAsync<UpdateCustomerProfileRequest, CustomerProfileResponse>("api/v1/customers/me", request);
}
