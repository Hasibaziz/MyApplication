using MyApplication.Domain.Common;

namespace MyApplication.Domain.Entities;

public sealed class Page : BaseEntity
{
    private Page() { }

    public Page(Guid moduleId, string name, string pageCode, string routePath, Guid? parentPageId = null, int sortOrder = 0)
    {
        if (moduleId == Guid.Empty) throw new ArgumentException("Module id is required.", nameof(moduleId));
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        ArgumentException.ThrowIfNullOrWhiteSpace(pageCode);
        ArgumentException.ThrowIfNullOrWhiteSpace(routePath);

        ModuleId = moduleId;
        Name = name.Trim();
        PageCode = pageCode.Trim().ToUpperInvariant();
        RoutePath = routePath.Trim();
        ParentPageId = parentPageId;
        SortOrder = sortOrder;
    }

    public Guid ModuleId { get; private set; }
    public Module Module { get; private init; } = null!;
    public Guid? ParentPageId { get; private set; }
    public Page? ParentPage { get; private init; }
    public ICollection<Page> ChildPages { get; private init; } = new List<Page>();
    public string Name { get; private set; } = string.Empty;
    public string PageCode { get; private set; } = string.Empty;
    public string RoutePath { get; private set; } = string.Empty;
    public int SortOrder { get; private set; }
    public bool IsActive { get; private set; } = true;
}
