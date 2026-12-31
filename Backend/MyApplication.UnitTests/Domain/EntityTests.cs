using MyApplication.Domain.Entities;
using MyApplication.Domain.Enums;

namespace MyApplication.UnitTests.Domain;

public sealed class EntityTests
{
    [Fact]
    public void Module_NormalizesCode()
    {
        var module = new Module("Administration", " administration ");

        Assert.Equal("ADMINISTRATION", module.Code);
    }

    [Fact]
    public void Page_RequiresUniqueIdentifiersAndParentMayBeNull()
    {
        Assert.Throws<ArgumentException>(() =>
            new Page(Guid.Empty, "Roles", "ADMINISTRATION.ROLES", "/administration/roles"));

        var page = new Page(Guid.NewGuid(), "Roles", " administration.roles ", "/administration/roles");
        Assert.Equal("ADMINISTRATION.ROLES", page.PageCode);
        Assert.Null(page.ParentPageId);
    }

    [Fact]
    public void UserPagePermissionOverride_PreservesExplicitEffect()
    {
        var value = new UserPagePermissionOverride(
            "user-id",
            Guid.NewGuid(),
            Guid.NewGuid(),
            PermissionEffect.Deny);

        Assert.Equal(PermissionEffect.Deny, value.Effect);
    }

    [Fact]
    public void RefreshToken_IsInactiveAfterRevocation()
    {
        var token = new RefreshToken("user-id", new string('a', 64), DateTimeOffset.UtcNow.AddHours(1));
        token.Revoke();

        Assert.False(token.IsActive);
        Assert.NotNull(token.RevokedAtUtc);
    }
}
