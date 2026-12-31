using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MyApplication.Domain.Entities;
using MyApplication.Infrastructure.Identity;

namespace MyApplication.Infrastructure.Persistence.Configurations;

public sealed class RolePagePermissionConfiguration : BaseEntityConfiguration<RolePagePermission>
{
    public override void Configure(EntityTypeBuilder<RolePagePermission> builder)
    {
        base.Configure(builder);
        builder.ToTable("RolePagePermissions");
        builder.Property(entity => entity.RoleId).HasMaxLength(450).IsRequired();
        builder.HasIndex(entity => new { entity.RoleId, entity.PageId, entity.PermissionActionId }).IsUnique();
        builder.HasOne<ApplicationRole>().WithMany().HasForeignKey(entity => entity.RoleId).OnDelete(DeleteBehavior.Cascade);
        builder.HasOne(entity => entity.Page).WithMany().HasForeignKey(entity => entity.PageId).OnDelete(DeleteBehavior.Cascade);
        builder.HasOne(entity => entity.PermissionAction).WithMany().HasForeignKey(entity => entity.PermissionActionId).OnDelete(DeleteBehavior.Cascade);
    }
}
