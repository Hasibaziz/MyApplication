using MyApplication.Domain.Common;

namespace MyApplication.Domain.Entities;

public sealed class Department : BaseEntity
{
    private Department()
    {
    }

    public Department(string name, string code, Guid? parentDepartmentId = null)
    {
        SetName(name);
        SetCode(code);
        ParentDepartmentId = parentDepartmentId;
    }

    public string Name { get; private set; } = string.Empty;
    public string Code { get; private set; } = string.Empty;
    public Guid? ParentDepartmentId { get; private set; }
    public Department? ParentDepartment { get; private init; }
    public ICollection<Department> ChildDepartments { get; private init; } = new List<Department>();
    public bool IsActive { get; private set; } = true;

    public void SetName(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("Department name is required.", nameof(name));
        }

        Name = name.Trim();
        MarkUpdated();
    }

    public void SetCode(string code)
    {
        if (string.IsNullOrWhiteSpace(code))
        {
            throw new ArgumentException("Department code is required.", nameof(code));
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
