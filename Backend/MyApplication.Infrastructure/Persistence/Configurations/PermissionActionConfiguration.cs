using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MyApplication.Domain.Entities;

namespace MyApplication.Infrastructure.Persistence.Configurations;

public sealed class PermissionActionConfiguration : BaseEntityConfiguration<PermissionAction>
{
    public override void Configure(EntityTypeBuilder<PermissionAction> builder)
    {
        base.Configure(builder);
        builder.ToTable("PermissionActions");
        builder.Property(entity => entity.Name).HasMaxLength(50).IsRequired();
        builder.Property(entity => entity.Code).HasConversion<int>().IsRequired();
        builder.HasIndex(entity => entity.Code).IsUnique();
    }
}
