using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MyApplication.Domain.Entities;

namespace MyApplication.Infrastructure.Persistence.Configurations;

public sealed class PermissionConfiguration : BaseEntityConfiguration<Permission>
{
    public override void Configure(EntityTypeBuilder<Permission> builder)
    {
        base.Configure(builder);
        builder.ToTable("Permissions");
        builder.Property(entity => entity.Name).HasMaxLength(100).IsRequired();
        builder.Property(entity => entity.Code).HasMaxLength(100).IsRequired();
        builder.Property(entity => entity.Description).HasMaxLength(500);
        builder.HasIndex(entity => entity.Code).IsUnique();
        builder.HasMany(entity => entity.RolePermissions)
            .WithOne(entity => entity.Permission)
            .HasForeignKey(entity => entity.PermissionId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
