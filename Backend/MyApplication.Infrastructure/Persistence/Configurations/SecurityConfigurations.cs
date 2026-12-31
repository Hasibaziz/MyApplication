using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MyApplication.Domain.Entities;
using MyApplication.Infrastructure.Identity;

namespace MyApplication.Infrastructure.Persistence.Configurations;

public sealed class RefreshTokenConfiguration : BaseEntityConfiguration<RefreshToken>
{
    public override void Configure(EntityTypeBuilder<RefreshToken> builder)
    {
        base.Configure(builder);
        builder.ToTable("RefreshTokens");
        builder.Property(entity => entity.UserId).HasMaxLength(450).IsRequired();
        builder.Property(entity => entity.TokenHash).HasMaxLength(64).IsRequired();
        builder.Property(entity => entity.ReplacedByTokenHash).HasMaxLength(64);
        builder.HasIndex(entity => entity.TokenHash).IsUnique();
        builder.HasIndex(entity => entity.ExpiresAtUtc);
        builder.HasOne<ApplicationUser>().WithMany().HasForeignKey(entity => entity.UserId).OnDelete(DeleteBehavior.Cascade);
    }
}

public sealed class AuditLogConfiguration : BaseEntityConfiguration<AuditLog>
{
    public override void Configure(EntityTypeBuilder<AuditLog> builder)
    {
        base.Configure(builder);
        builder.ToTable("AuditLogs");
        builder.Property(entity => entity.Action).HasMaxLength(100).IsRequired();
        builder.Property(entity => entity.EntityName).HasMaxLength(200).IsRequired();
        builder.Property(entity => entity.EntityId).HasMaxLength(450);
        builder.Property(entity => entity.UserId).HasMaxLength(450);
        builder.Property(entity => entity.Details).HasMaxLength(4000);
        builder.HasIndex(entity => entity.CreatedAtUtc);
        builder.HasIndex(entity => entity.EntityName);
    }
}
