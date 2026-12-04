using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using VitalGym.Domain.Entities;

namespace VitalGym.Infrastructure.Configurations;

public class GymSettingsConfiguration : IEntityTypeConfiguration<GymSettings>
{
    public const string DefaultTemplate =
        "مرحبا {name}، نذكرك بأن اشتراكك في {gym} (باقة {plan}) ينتهي بتاريخ {date}. يسعدنا تجديدك معنا.";

    public void Configure(EntityTypeBuilder<GymSettings> builder)
    {
        builder.ToTable("GymSettings");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).ValueGeneratedNever();

        builder.Property(x => x.GymName).IsRequired().HasMaxLength(100);
        builder.Property(x => x.Phone).HasMaxLength(30);
        builder.Property(x => x.Address).HasMaxLength(300);
        builder.Property(x => x.RenewalMessageTemplate).IsRequired().HasMaxLength(1000);

        builder.HasData(new GymSettings
        {
            Id = 1,
            GymName = "Gym Vital",
            RenewalMessageTemplate = DefaultTemplate
        });
    }
}