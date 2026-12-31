using MyApplication.Domain.Common;

namespace MyApplication.Domain.Entities;

public sealed class UserDepartmentPermission : BaseEntity
{
    private UserDepartmentPermission()
    {
    }

    public UserDepartmentPermission(string userId, Guid departmentId, bool includeDescendants)
    {
        if (string.IsNullOrWhiteSpace(userId))
        {
            throw new ArgumentException("User id is required.", nameof(userId));
        }

        if (departmentId == Guid.Empty)
        {
            throw new ArgumentException("Department id is required.", nameof(departmentId));
        }

        UserId = userId;
        DepartmentId = departmentId;
        IncludeDescendants = includeDescendants;
    }

    public string UserId { get; private set; } = string.Empty;
    public Guid DepartmentId { get; private set; }
    public Department Department { get; private init; } = null!;
    public bool IncludeDescendants { get; private set; }

    public void SetIncludeDescendants(bool includeDescendants)
    {
        IncludeDescendants = includeDescendants;
        MarkUpdated();
    }
}
