using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MyApplication.Domain.Entities;
using MyApplication.Infrastructure.Identity;

namespace MyApplication.Infrastructure.Persistence.Configurations;

public sealed class UserPagePermissionOverrideConfiguration : BaseEntityConfiguration<UserPagePermissionOverride>
{
    public override void Configure(EntityTypeBuilder<UserPagePermissionOverride> builder)
    {
        base.Configure(builder);
        builder.ToTable("UserPagePermissionOverrides");
        builder.Property(entity => entity.UserId).HasMaxLength(450).IsRequired();
        builder.Property(entity => entity.Effect).HasConversion<int>().IsRequired();
        builder.HasIndex(entity => new { entity.UserId, entity.PageId, entity.PermissionActionId }).IsUnique();
        builder.HasOne<ApplicationUser>().WithMany().HasForeignKey(entity => entity.UserId).OnDelete(DeleteBehavior.Cascade);
        builder.HasOne(entity => entity.Page).WithMany().HasForeignKey(entity => entity.PageId).OnDelete(DeleteBehavior.Cascade);
        builder.HasOne(entity => entity.PermissionAction).WithMany().HasForeignKey(entity => entity.PermissionActionId).OnDelete(DeleteBehavior.Cascade);
    }
}
