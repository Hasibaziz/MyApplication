using MyApplication.Domain.Entities;

namespace MyApplication.UnitTests.Domain;

public sealed class EntityTests
{
    [Fact]
    public void ModuleDefinition_NormalizesCode()
    {
        var module = new ModuleDefinition("Administration", " administration ");

        Assert.Equal("ADMINISTRATION", module.Code);
        Assert.True(module.IsActive);
    }

    [Fact]
    public void RolePermission_RequiresRoleAndPermission()
    {
        Assert.Throws<ArgumentException>(() => new RolePermission(" ", Guid.NewGuid()));
        Assert.Throws<ArgumentException>(() => new RolePermission("role-id", Guid.Empty));
    }

    [Fact]
    public void PageDefinition_RequiresModuleAndRoute()
    {
        Assert.Throws<ArgumentException>(() =>
            new PageDefinition(Guid.Empty, "Roles", "/administration/roles"));
        Assert.Throws<ArgumentException>(() =>
            new PageDefinition(Guid.NewGuid(), "Roles", " "));
    }
}
