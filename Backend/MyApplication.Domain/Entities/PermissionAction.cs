using MyApplication.Domain.Common;
using MyApplication.Domain.Enums;

namespace MyApplication.Domain.Entities;

public sealed class PermissionAction : BaseEntity
{
    private PermissionAction() { }

    public PermissionAction(PermissionActionCode code)
    {
        Code = code;
        Name = code.ToString().ToUpperInvariant();
    }

    public PermissionActionCode Code { get; private set; }
    public string Name { get; private set; } = string.Empty;
}
