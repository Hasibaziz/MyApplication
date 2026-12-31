using MyApplication.Domain.Common;

namespace MyApplication.Domain.Entities;

public sealed class PageDefinition : BaseEntity
{
    private PageDefinition()
    {
    }

    public PageDefinition(Guid moduleId, string name, string route, string? description = null)
    {
        if (moduleId == Guid.Empty)
        {
            throw new ArgumentException("Module id is required.", nameof(moduleId));
        }

        ModuleId = moduleId;
        SetName(name);
        SetRoute(route);
        Description = description;
    }

    public Guid ModuleId { get; private set; }
    public ModuleDefinition Module { get; private init; } = null!;
    public string Name { get; private set; } = string.Empty;
    public string Route { get; private set; } = string.Empty;
    public string? Description { get; private set; }
    public bool IsActive { get; private set; } = true;
    public ICollection<Permission> Permissions { get; private init; } = new List<Permission>();

    public void SetName(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("Page name is required.", nameof(name));
        }

        Name = name.Trim();
        MarkUpdated();
    }

    public void SetRoute(string route)
    {
        if (string.IsNullOrWhiteSpace(route))
        {
            throw new ArgumentException("Page route is required.", nameof(route));
        }

        Route = route.Trim();
        MarkUpdated();
    }

    public void SetActive(bool isActive)
    {
        IsActive = isActive;
        MarkUpdated();
    }
}
