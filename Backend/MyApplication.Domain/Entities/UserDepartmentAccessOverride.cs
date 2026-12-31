using MyApplication.Domain.Common;
using MyApplication.Domain.Enums;

namespace MyApplication.Domain.Entities;

public sealed class UserDepartmentAccessOverride : BaseEntity
{
    private UserDepartmentAccessOverride() { }

    public UserDepartmentAccessOverride(string userId, DataAccessMode mode, Guid? departmentId = null)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(userId);
        UserId = userId;
        Mode = mode;
        DepartmentId = departmentId;
    }

    public string UserId { get; private set; } = string.Empty;
    public DataAccessMode Mode { get; private set; }
    public Guid? DepartmentId { get; private set; }
    public Department? Department { get; private init; }
}
