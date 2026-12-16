namespace BankSystem.Domain.Enums;

public enum KycStatus
{
    NotStarted = 1,
    PendingSession = 2,
    InReview = 3,
    Approved = 4,
    Rejected = 5,
    Failed = 6,
    Expired = 7,
    ManualReviewRequired = 8
}
