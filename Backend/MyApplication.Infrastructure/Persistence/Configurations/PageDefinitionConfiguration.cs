using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MyApplication.Domain.Entities;

namespace MyApplication.Infrastructure.Persistence.Configurations;

public sealed class PageDefinitionConfiguration : BaseEntityConfiguration<PageDefinition>
{
    public override void Configure(EntityTypeBuilder<PageDefinition> builder)
    {
        base.Configure(builder);
        builder.ToTable("Pages");
        builder.Property(entity => entity.Name).HasMaxLength(100).IsRequired();
        builder.Property(entity => entity.Route).HasMaxLength(300).IsRequired();
        builder.Property(entity => entity.Description).HasMaxLength(500);
        builder.HasIndex(entity => new { entity.ModuleId, entity.Route }).IsUnique();
        builder.HasMany(entity => entity.Permissions)
            .WithOne(entity => entity.Page)
            .HasForeignKey(entity => entity.PageId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
