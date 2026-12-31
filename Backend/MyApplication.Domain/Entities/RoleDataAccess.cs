using MyApplication.Domain.Common;
using MyApplication.Domain.Enums;

namespace MyApplication.Domain.Entities;

public sealed class RoleDataAccess : BaseEntity
{
    private RoleDataAccess() { }

    public RoleDataAccess(string roleId, DataAccessMode mode)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(roleId);
        RoleId = roleId;
        Mode = mode;
    }

    public string RoleId { get; private set; } = string.Empty;
    public DataAccessMode Mode { get; private set; }
}
