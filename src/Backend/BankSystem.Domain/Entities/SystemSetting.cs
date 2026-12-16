using BankSystem.Domain.Common;

namespace BankSystem.Domain.Entities;

public sealed class SystemSetting : BaseEntity
{
    public string Key { get; private set; } = string.Empty;
    public string Value { get; private set; } = string.Empty;
    public string? Description { get; private set; }

    private SystemSetting() { }

    public SystemSetting(string key, string value, string? description = null)
    {
        Key = key;
        Value = value;
        Description = description;
    }
}
