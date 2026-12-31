using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MyApplication.Domain.Entities;

namespace MyApplication.Infrastructure.Persistence.Configurations;

public sealed class PageConfiguration : BaseEntityConfiguration<Page>
{
    public override void Configure(EntityTypeBuilder<Page> builder)
    {
        base.Configure(builder);
        builder.ToTable("Pages");
        builder.Property(entity => entity.Name).HasMaxLength(100).IsRequired();
        builder.Property(entity => entity.PageCode).HasMaxLength(100).IsRequired();
        builder.Property(entity => entity.RoutePath).HasMaxLength(300).IsRequired();
        builder.HasIndex(entity => entity.PageCode).IsUnique();
        builder.HasIndex(entity => entity.RoutePath).IsUnique();
        builder.HasOne(entity => entity.ParentPage).WithMany(entity => entity.ChildPages).HasForeignKey(entity => entity.ParentPageId).OnDelete(DeleteBehavior.Restrict);
    }
}
