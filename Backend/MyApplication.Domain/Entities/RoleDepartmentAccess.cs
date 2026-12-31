using MyApplication.Domain.Common;

namespace MyApplication.Domain.Entities;

public sealed class RoleDepartmentAccess : BaseEntity
{
    private RoleDepartmentAccess() { }

    public RoleDepartmentAccess(string roleId, Guid departmentId)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(roleId);
        if (departmentId == Guid.Empty) throw new ArgumentException("Department id is required.", nameof(departmentId));
        RoleId = roleId;
        DepartmentId = departmentId;
    }

    public string RoleId { get; private set; } = string.Empty;
    public Guid DepartmentId { get; private set; }
    public Department Department { get; private init; } = null!;
}
