namespace MyApplication.Domain.Common;

public abstract class BaseEntity
{
    public Guid Id { get; protected set; } = Guid.NewGuid();
    public DateTimeOffset CreatedAtUtc { get; protected set; } = DateTimeOffset.UtcNow;
    public DateTimeOffset? UpdatedAtUtc { get; protected set; }
    public byte[] RowVersion { get; protected set; } = Array.Empty<byte>();

    public void MarkUpdated(DateTimeOffset? timestamp = null)
    {
        UpdatedAtUtc = timestamp ?? DateTimeOffset.UtcNow;
    }
}
