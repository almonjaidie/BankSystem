using BankSystem.Domain.Common;

namespace BankSystem.Domain.Entities;

public sealed class Role : BaseEntity
{
    public string Name { get; private set; } = string.Empty;
    public string NormalizedName { get; private set; } = string.Empty;
    public string? Description { get; private set; }

    public ICollection<RolePermission> RolePermissions { get; private set; } = new List<RolePermission>();
    public ICollection<UserRole> UserRoles { get; private set; } = new List<UserRole>();

    private Role() { }

    public Role(string name, string? description = null)
    {
        Name = name.Trim();
        NormalizedName = Name.ToUpperInvariant();
        Description = description;
    }
}
