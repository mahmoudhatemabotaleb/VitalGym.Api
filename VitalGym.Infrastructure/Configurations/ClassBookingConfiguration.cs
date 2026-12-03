using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using VitalGym.Domain.Entities;

namespace VitalGym.Infrastructure.Configurations;

public class ClassBookingConfiguration : IEntityTypeConfiguration<ClassBooking>
{
    public void Configure(EntityTypeBuilder<ClassBooking> builder)
    {
        builder.ToTable("ClassBookings");
        builder.HasKey(x => x.Id);

        builder.Property(x => x.Status).HasConversion<string>().HasMaxLength(20);

        // العضو مينفعش يتحجز في نفس الحصة مرتين (حتى لو ألغى وحجز تاني، بنعيد تفعيل نفس السجل)
        builder.HasIndex(x => new { x.ClassId, x.MemberId }).IsUnique();

        builder.HasOne(x => x.Class)
            .WithMany(c => c.Bookings)
            .HasForeignKey(x => x.ClassId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.Member)
            .WithMany()
            .HasForeignKey(x => x.MemberId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}