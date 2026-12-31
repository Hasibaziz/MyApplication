using MyApplication.Domain.Common;

namespace MyApplication.Domain.Entities;

public sealed class UserPermission : BaseEntity
{
    private UserPermission()
    {
    }

    public UserPermission(string userId, Guid permissionId, bool isGranted)
    {
        if (string.IsNullOrWhiteSpace(userId))
        {
            throw new ArgumentException("User id is required.", nameof(userId));
        }

        if (permissionId == Guid.Empty)
        {
            throw new ArgumentException("Permission id is required.", nameof(permissionId));
        }

        UserId = userId;
        PermissionId = permissionId;
        IsGranted = isGranted;
    }

    public string UserId { get; private set; } = string.Empty;
    public Guid PermissionId { get; private set; }
    public Permission Permission { get; private init; } = null!;
    public bool IsGranted { get; private set; }

    public void SetGranted(bool isGranted)
    {
        IsGranted = isGranted;
        MarkUpdated();
    }
}
