using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MyApplication.Domain.Entities;

namespace MyApplication.Infrastructure.Persistence.Configurations;

public sealed class DepartmentConfiguration : BaseEntityConfiguration<Department>
{
    public override void Configure(EntityTypeBuilder<Department> builder)
    {
        base.Configure(builder);
        builder.ToTable("Departments");
        builder.Property(entity => entity.Name).HasMaxLength(100).IsRequired();
        builder.Property(entity => entity.Code).HasMaxLength(50).IsRequired();
        builder.HasIndex(entity => entity.Code).IsUnique();
        builder.HasOne(entity => entity.ParentDepartment)
            .WithMany(entity => entity.ChildDepartments)
            .HasForeignKey(entity => entity.ParentDepartmentId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
