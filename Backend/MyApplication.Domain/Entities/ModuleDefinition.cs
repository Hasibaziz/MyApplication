using MyApplication.Domain.Common;

namespace MyApplication.Domain.Entities;

public sealed class ModuleDefinition : BaseEntity
{
    private ModuleDefinition()
    {
    }

    public ModuleDefinition(string name, string code, string? description = null)
    {
        SetName(name);
        SetCode(code);
        Description = description;
    }

    public string Name { get; private set; } = string.Empty;
    public string Code { get; private set; } = string.Empty;
    public string? Description { get; private set; }
    public bool IsActive { get; private set; } = true;
    public ICollection<PageDefinition> Pages { get; private init; } = new List<PageDefinition>();

    public void SetName(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("Module name is required.", nameof(name));
        }

        Name = name.Trim();
        MarkUpdated();
    }

    public void SetCode(string code)
    {
        if (string.IsNullOrWhiteSpace(code))
        {
            throw new ArgumentException("Module code is required.", nameof(code));
        }

        Code = code.Trim().ToUpperInvariant();
        MarkUpdated();
    }

    public void SetActive(bool isActive)
    {
        IsActive = isActive;
        MarkUpdated();
    }
}
