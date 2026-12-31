using MyApplication.Domain.Common;

namespace MyApplication.Domain.Entities;

public sealed class AuditLog : BaseEntity
{
    private AuditLog() { }

    public AuditLog(string action, string entityName, string? entityId, string? userId, string? details)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(action);
        ArgumentException.ThrowIfNullOrWhiteSpace(entityName);
        Action = action;
        EntityName = entityName;
        EntityId = entityId;
        UserId = userId;
        Details = details;
    }

    public string Action { get; private set; } = string.Empty;
    public string EntityName { get; private set; } = string.Empty;
    public string? EntityId { get; private set; }
    public string? UserId { get; private set; }
    public string? Details { get; private set; }
}
