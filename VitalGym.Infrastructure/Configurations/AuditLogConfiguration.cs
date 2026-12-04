using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using VitalGym.Domain.Entities;

namespace VitalGym.Infrastructure.Configurations;

public class AuditLogConfiguration : IEntityTypeConfiguration<AuditLog>
{
    public void Configure(EntityTypeBuilder<AuditLog> builder)
    {
        builder.ToTable("AuditLogs");
        builder.HasKey(x => x.Id);

        builder.Property(x => x.UserName).HasMaxLength(150);
        builder.Property(x => x.Method).IsRequired().HasMaxLength(10);
        builder.Property(x => x.Path).IsRequired().HasMaxLength(300);
        builder.Property(x => x.QueryString).HasMaxLength(500);
        builder.Property(x => x.IpAddress).HasMaxLength(64);
        builder.Property(x => x.ErrorCode).HasMaxLength(60);

        builder.HasIndex(x => x.OccurredAtUtc);
    }
}