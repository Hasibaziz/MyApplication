using MyApplication.Domain.Common;

namespace MyApplication.Domain.Entities;

public sealed class RolePagePermission : BaseEntity
{
    private RolePagePermission() { }

    public RolePagePermission(string roleId, Guid pageId, Guid permissionActionId)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(roleId);
        if (pageId == Guid.Empty) throw new ArgumentException("Page id is required.", nameof(pageId));
        if (permissionActionId == Guid.Empty) throw new ArgumentException("Permission action id is required.", nameof(permissionActionId));

        RoleId = roleId;
        PageId = pageId;
        PermissionActionId = permissionActionId;
    }

    public string RoleId { get; private set; } = string.Empty;
    public Guid PageId { get; private set; }
    public Page Page { get; private init; } = null!;
    public Guid PermissionActionId { get; private set; }
    public PermissionAction PermissionAction { get; private init; } = null!;
}
