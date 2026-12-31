using MyApplication.Domain.Common;
using MyApplication.Domain.Enums;

namespace MyApplication.Domain.Entities;

public sealed class UserPagePermissionOverride : BaseEntity
{
    private UserPagePermissionOverride() { }

    public UserPagePermissionOverride(string userId, Guid pageId, Guid permissionActionId, PermissionEffect effect)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(userId);
        if (pageId == Guid.Empty) throw new ArgumentException("Page id is required.", nameof(pageId));
        if (permissionActionId == Guid.Empty) throw new ArgumentException("Permission action id is required.", nameof(permissionActionId));

        UserId = userId;
        PageId = pageId;
        PermissionActionId = permissionActionId;
        Effect = effect;
    }

    public string UserId { get; private set; } = string.Empty;
    public Guid PageId { get; private set; }
    public Page Page { get; private init; } = null!;
    public Guid PermissionActionId { get; private set; }
    public PermissionAction PermissionAction { get; private init; } = null!;
    public PermissionEffect Effect { get; private set; }
}
