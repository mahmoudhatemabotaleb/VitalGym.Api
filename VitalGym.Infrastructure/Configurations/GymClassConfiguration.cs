using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using VitalGym.Domain.Entities;

namespace VitalGym.Infrastructure.Configurations;

public class GymClassConfiguration : IEntityTypeConfiguration<GymClass>
{
    public void Configure(EntityTypeBuilder<GymClass> builder)
    {
        builder.ToTable("GymClasses", t =>
        {
            t.HasCheckConstraint("CK_GymClasses_Times", "[EndsAt] > [StartsAt]");
            t.HasCheckConstraint("CK_GymClasses_Capacity", "[Capacity] > 0");
        });

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Name).IsRequired().HasMaxLength(100);
        builder.Property(x => x.Room).HasMaxLength(50);

        builder.HasIndex(x => x.StartsAt);

        // لو المدرب اتمسح، الحصص التاريخية تفضل ومرجع المدرب بيفضى
        builder.HasOne(x => x.Trainer)
            .WithMany(t => t.Classes)
            .HasForeignKey(x => x.TrainerId)
            .IsRequired(false)
            .OnDelete(DeleteBehavior.SetNull);
    }
}