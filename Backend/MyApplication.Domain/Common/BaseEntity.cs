namespace MyApplication.Domain.Common;

public abstract class BaseEntity
{
    public Guid Id { get; protected set; } = Guid.NewGuid();
    public DateTimeOffset CreatedAtUtc { get; protected set; } = DateTimeOffset.UtcNow;
    public DateTimeOffset? UpdatedAtUtc { get; protected set; }

    public void MarkUpdated(DateTimeOffset? timestamp = null)
    {
        UpdatedAtUtc = timestamp ?? DateTimeOffset.UtcNow;
    }
}
