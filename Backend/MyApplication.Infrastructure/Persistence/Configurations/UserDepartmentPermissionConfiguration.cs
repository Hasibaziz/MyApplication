using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MyApplication.Domain.Entities;
using MyApplication.Infrastructure.Identity;

namespace MyApplication.Infrastructure.Persistence.Configurations;

public sealed class UserDepartmentPermissionConfiguration : BaseEntityConfiguration<UserDepartmentPermission>
{
    public override void Configure(EntityTypeBuilder<UserDepartmentPermission> builder)
    {
        base.Configure(builder);
        builder.ToTable("UserDepartmentPermissions");
        builder.Property(entity => entity.UserId).HasMaxLength(450).IsRequired();
        builder.HasIndex(entity => new { entity.UserId, entity.DepartmentId }).IsUnique();
        builder.HasOne<ApplicationUser>()
            .WithMany()
            .HasForeignKey(entity => entity.UserId)
            .OnDelete(DeleteBehavior.Cascade);
        builder.HasOne(entity => entity.Department)
            .WithMany()
            .HasForeignKey(entity => entity.DepartmentId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
