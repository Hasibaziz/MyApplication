using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MyApplication.Domain.Entities;
using MyApplication.Infrastructure.Identity;

namespace MyApplication.Infrastructure.Persistence.Configurations;

public sealed class RolePermissionConfiguration : BaseEntityConfiguration<RolePermission>
{
    public override void Configure(EntityTypeBuilder<RolePermission> builder)
    {
        base.Configure(builder);
        builder.ToTable("RolePermissions");
        builder.Property(entity => entity.RoleId).HasMaxLength(450).IsRequired();
        builder.HasIndex(entity => new { entity.RoleId, entity.PermissionId }).IsUnique();
        builder.HasOne<ApplicationRole>()
            .WithMany()
            .HasForeignKey(entity => entity.RoleId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
