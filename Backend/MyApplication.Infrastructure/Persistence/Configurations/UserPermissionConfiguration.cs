using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MyApplication.Domain.Entities;
using MyApplication.Infrastructure.Identity;

namespace MyApplication.Infrastructure.Persistence.Configurations;

public sealed class UserPermissionConfiguration : BaseEntityConfiguration<UserPermission>
{
    public override void Configure(EntityTypeBuilder<UserPermission> builder)
    {
        base.Configure(builder);
        builder.ToTable("UserPermissions");
        builder.Property(entity => entity.UserId).HasMaxLength(450).IsRequired();
        builder.HasIndex(entity => new { entity.UserId, entity.PermissionId }).IsUnique();
        builder.HasOne<ApplicationUser>()
            .WithMany()
            .HasForeignKey(entity => entity.UserId)
            .OnDelete(DeleteBehavior.Cascade);
        builder.HasOne(entity => entity.Permission)
            .WithMany()
            .HasForeignKey(entity => entity.PermissionId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
