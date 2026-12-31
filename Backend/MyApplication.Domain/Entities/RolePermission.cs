using MyApplication.Domain.Common;

namespace MyApplication.Domain.Entities;

public sealed class RolePermission : BaseEntity
{
    private RolePermission()
    {
    }

    public RolePermission(string roleId, Guid permissionId)
    {
        if (string.IsNullOrWhiteSpace(roleId))
        {
            throw new ArgumentException("Role id is required.", nameof(roleId));
        }

        if (permissionId == Guid.Empty)
        {
            throw new ArgumentException("Permission id is required.", nameof(permissionId));
        }

        RoleId = roleId;
        PermissionId = permissionId;
    }

    public string RoleId { get; private set; } = string.Empty;
    public Guid PermissionId { get; private set; }
    public Permission Permission { get; private init; } = null!;
}
