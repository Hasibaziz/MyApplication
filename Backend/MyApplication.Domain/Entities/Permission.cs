using MyApplication.Domain.Common;

namespace MyApplication.Domain.Entities;

public sealed class Permission : BaseEntity
{
    private Permission()
    {
    }

    public Permission(Guid pageId, string name, string code, string? description = null)
    {
        if (pageId == Guid.Empty)
        {
            throw new ArgumentException("Page id is required.", nameof(pageId));
        }

        PageId = pageId;
        SetName(name);
        SetCode(code);
        Description = description;
    }

    public Guid PageId { get; private set; }
    public PageDefinition Page { get; private init; } = null!;
    public string Name { get; private set; } = string.Empty;
    public string Code { get; private set; } = string.Empty;
    public string? Description { get; private set; }
    public ICollection<RolePermission> RolePermissions { get; private init; } = new List<RolePermission>();

    public void SetName(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("Permission name is required.", nameof(name));
        }

        Name = name.Trim();
        MarkUpdated();
    }

    public void SetCode(string code)
    {
        if (string.IsNullOrWhiteSpace(code))
        {
            throw new ArgumentException("Permission code is required.", nameof(code));
        }

        Code = code.Trim().ToUpperInvariant();
        MarkUpdated();
    }
}
