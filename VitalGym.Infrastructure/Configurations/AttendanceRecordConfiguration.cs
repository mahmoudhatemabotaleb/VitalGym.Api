using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using VitalGym.Domain.Entities;

namespace VitalGym.Infrastructure.Configurations;

public class AttendanceRecordConfiguration : IEntityTypeConfiguration<AttendanceRecord>
{
    public void Configure(EntityTypeBuilder<AttendanceRecord> builder)
    {
        builder.ToTable("AttendanceRecords", t =>
        {
            t.HasCheckConstraint("CK_AttendanceRecords_Times",
                "[CheckOutAt] IS NULL OR [CheckOutAt] >= [CheckInAt]");
        });

        builder.HasKey(x => x.Id);

        builder.Property(x => x.RecordedBy).HasMaxLength(150);
        builder.Property(x => x.Notes).HasMaxLength(500);

        builder.HasIndex(x => x.CheckInAt);

        // أهم قاعدة: العضو الواحد مينفعش يبقى عنده أكتر من زيارة مفتوحة
        builder.HasIndex(x => x.MemberId)
            .IsUnique()
            .HasFilter("[CheckOutAt] IS NULL");

        builder.HasOne(x => x.Member)
            .WithMany(m => m.AttendanceRecords)
            .HasForeignKey(x => x.MemberId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}