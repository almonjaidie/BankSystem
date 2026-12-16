using BankSystem.Domain.Common;

namespace BankSystem.Domain.Entities;

public sealed class Permission : BaseEntity
{
    public string Code { get; private set; } = string.Empty;
    public string Name { get; private set; } = string.Empty;
    public string? Description { get; private set; }

    public ICollection<RolePermission> RolePermissions { get; private set; } = new List<RolePermission>();

    private Permission() { }

    public Permission(string code, string name, string? description = null)
    {
        Code = code.Trim();
        Name = name.Trim();
        Description = description;
    }
}
