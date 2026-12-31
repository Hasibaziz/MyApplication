using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MyApplication.Domain.Entities;
using MyApplication.Infrastructure.Identity;

namespace MyApplication.Infrastructure.Persistence.Configurations;

public sealed class RoleDataAccessConfiguration : BaseEntityConfiguration<RoleDataAccess>
{
    public override void Configure(EntityTypeBuilder<RoleDataAccess> builder)
    {
        base.Configure(builder);
        builder.ToTable("RoleDataAccess");
        builder.Property(entity => entity.RoleId).HasMaxLength(450).IsRequired();
        builder.Property(entity => entity.Mode).HasConversion<int>().IsRequired();
        builder.HasIndex(entity => entity.RoleId).IsUnique();
        builder.HasOne<ApplicationRole>().WithMany().HasForeignKey(entity => entity.RoleId).OnDelete(DeleteBehavior.Cascade);
    }
}

public sealed class RoleDepartmentAccessConfiguration : BaseEntityConfiguration<RoleDepartmentAccess>
{
    public override void Configure(EntityTypeBuilder<RoleDepartmentAccess> builder)
    {
        base.Configure(builder);
        builder.ToTable("RoleDepartmentAccess");
        builder.Property(entity => entity.RoleId).HasMaxLength(450).IsRequired();
        builder.HasIndex(entity => new { entity.RoleId, entity.DepartmentId }).IsUnique();
        builder.HasOne<ApplicationRole>().WithMany().HasForeignKey(entity => entity.RoleId).OnDelete(DeleteBehavior.Cascade);
        builder.HasOne(entity => entity.Department).WithMany().HasForeignKey(entity => entity.DepartmentId).OnDelete(DeleteBehavior.Cascade);
    }
}

public sealed class UserDepartmentAccessOverrideConfiguration : BaseEntityConfiguration<UserDepartmentAccessOverride>
{
    public override void Configure(EntityTypeBuilder<UserDepartmentAccessOverride> builder)
    {
        base.Configure(builder);
        builder.ToTable("UserDepartmentAccessOverrides");
        builder.Property(entity => entity.UserId).HasMaxLength(450).IsRequired();
        builder.Property(entity => entity.Mode).HasConversion<int>().IsRequired();
        builder.HasIndex(entity => new { entity.UserId, entity.DepartmentId }).IsUnique();
        builder.HasOne<ApplicationUser>().WithMany().HasForeignKey(entity => entity.UserId).OnDelete(DeleteBehavior.Cascade);
        builder.HasOne(entity => entity.Department).WithMany().HasForeignKey(entity => entity.DepartmentId).OnDelete(DeleteBehavior.Cascade);
    }
}
