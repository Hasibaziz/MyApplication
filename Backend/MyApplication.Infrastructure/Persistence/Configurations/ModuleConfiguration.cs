using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MyApplication.Domain.Entities;

namespace MyApplication.Infrastructure.Persistence.Configurations;

public sealed class ModuleConfiguration : BaseEntityConfiguration<Module>
{
    public override void Configure(EntityTypeBuilder<Module> builder)
    {
        base.Configure(builder);
        builder.ToTable("Modules");
        builder.Property(entity => entity.Name).HasMaxLength(100).IsRequired();
        builder.Property(entity => entity.Code).HasMaxLength(50).IsRequired();
        builder.HasIndex(entity => entity.Code).IsUnique();
        builder.HasMany(entity => entity.Pages).WithOne(entity => entity.Module).HasForeignKey(entity => entity.ModuleId).OnDelete(DeleteBehavior.Restrict);
    }
}
