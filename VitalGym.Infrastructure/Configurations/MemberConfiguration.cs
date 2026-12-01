using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using VitalGym.Domain.Entities;

namespace VitalGym.Infrastructure.Configurations;

public class MemberConfiguration : IEntityTypeConfiguration<Member>
{
    public void Configure(EntityTypeBuilder<Member> builder)
    {
        builder.ToTable("Members");
        builder.HasKey(x => x.Id);

        builder.Property(x => x.MemberCode).IsRequired().HasMaxLength(20);
        builder.HasIndex(x => x.MemberCode).IsUnique();

        builder.Property(x => x.FullName).IsRequired().HasMaxLength(150);

        builder.Property(x => x.Phone).IsRequired().HasMaxLength(30);
        builder.HasIndex(x => x.Phone);

        builder.Property(x => x.Email).HasMaxLength(254);
        builder.Property(x => x.Gender).HasMaxLength(20);
        builder.Property(x => x.EmergencyPhone).HasMaxLength(30);
        builder.Property(x => x.Notes).HasMaxLength(1000);
    }
}