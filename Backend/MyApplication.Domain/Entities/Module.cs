using MyApplication.Domain.Common;

namespace MyApplication.Domain.Entities;

public sealed class Module : BaseEntity
{
    private Module() { }

    public Module(string name, string code, int sortOrder = 0)
    {
        SetName(name);
        SetCode(code);
        SortOrder = sortOrder;
    }

    public string Name { get; private set; } = string.Empty;
    public string Code { get; private set; } = string.Empty;
    public int SortOrder { get; private set; }
    public bool IsActive { get; private set; } = true;
    public ICollection<Page> Pages { get; private init; } = new List<Page>();

    public void SetName(string name)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        Name = name.Trim();
        MarkUpdated();
    }

    public void SetCode(string code)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(code);
        Code = code.Trim().ToUpperInvariant();
        MarkUpdated();
    }

    public void SetSortOrder(int sortOrder)
    {
        SortOrder = sortOrder;
        MarkUpdated();
    }

    public void SetActive(bool isActive)
    {
        IsActive = isActive;
        MarkUpdated();
    }
}
