using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using VitalGym.Domain.Entities;

namespace VitalGym.Infrastructure.Configurations;

public class MembershipPlanConfiguration : IEntityTypeConfiguration<MembershipPlan>
{
    public void Configure(EntityTypeBuilder<MembershipPlan> builder)
    {
        builder.ToTable("MembershipPlans", t =>
        {
            t.HasCheckConstraint("CK_MembershipPlans_DurationDays", "[DurationDays] > 0");
            t.HasCheckConstraint("CK_MembershipPlans_Price", "[Price] >= 0");
        });

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Name).IsRequired().HasMaxLength(100);
        builder.HasIndex(x => x.Name).IsUnique();

        builder.Property(x => x.Price).HasColumnType("decimal(18,2)");
        builder.Property(x => x.Description).HasMaxLength(500);

        builder.HasData(
            new MembershipPlan { Id = Guid.Parse("a1111111-1111-1111-1111-111111111111"), Name = "شهري", DurationDays = 30, Price = 0m, IsActive = true },
            new MembershipPlan { Id = Guid.Parse("a2222222-2222-2222-2222-222222222222"), Name = "ربع سنوي", DurationDays = 90, Price = 0m, IsActive = true },
            new MembershipPlan { Id = Guid.Parse("a3333333-3333-3333-3333-333333333333"), Name = "سنوي", DurationDays = 365, Price = 0m, IsActive = true }
        );
    }
}