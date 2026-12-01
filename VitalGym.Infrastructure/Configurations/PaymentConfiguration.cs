using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using VitalGym.Domain.Entities;

namespace VitalGym.Infrastructure.Configurations;

public class PaymentConfiguration : IEntityTypeConfiguration<Payment>
{
    public void Configure(EntityTypeBuilder<Payment> builder)
    {
        builder.ToTable("Payments", t =>
        {
            t.HasCheckConstraint("CK_Payments_Amount", "[Amount] > 0");
        });

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Amount).HasColumnType("decimal(18,2)");
        builder.Property(x => x.Method).HasConversion<string>().HasMaxLength(20);
        builder.Property(x => x.PaymentType).IsRequired().HasMaxLength(30);
        builder.Property(x => x.ReferenceNo).HasMaxLength(80);
        builder.Property(x => x.Notes).HasMaxLength(500);
        builder.Property(x => x.IdempotencyKey).HasMaxLength(100);

        builder.HasIndex(x => x.PaymentDate);

        builder.HasIndex(x => x.IdempotencyKey)
            .IsUnique()
            .HasFilter("[IdempotencyKey] IS NOT NULL");

        builder.HasOne(x => x.Member)
            .WithMany(m => m.Payments)
            .HasForeignKey(x => x.MemberId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.Subscription)
            .WithMany(s => s.Payments)
            .HasForeignKey(x => x.SubscriptionId)
            .IsRequired(false)
            .OnDelete(DeleteBehavior.Restrict);
    }
}                      