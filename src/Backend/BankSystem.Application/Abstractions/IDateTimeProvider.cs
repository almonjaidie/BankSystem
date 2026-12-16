namespace BankSystem.Application.Abstractions;

public interface IDateTimeProvider
{
    DateTime UtcNow { get; }
}
