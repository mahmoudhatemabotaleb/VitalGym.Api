using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using VitalGym.Domain.Entities;

namespace VitalGym.Infrastructure.Configurations;

public class DailyCashClosingConfiguration : IEntityTypeConfiguration<DailyCashClosing>
{
    public void Configure(EntityTypeBuilder<DailyCashClosing> builder)
    {
        builder.ToTable("DailyCashClosings", t =>
        {
            t.HasCheckConstraint("CK_DailyCashClosings_ActualCash", "[ActualCash] >= 0");
        });

        builder.HasKey(x => x.Id);

        builder.Property(x => x.TotalIncome).HasColumnType("decimal(18,2)");
        builder.Property(x => x.TotalExpenses).HasColumnType("decimal(18,2)");
        builder.Property(x => x.CashIncome).HasColumnType("decimal(18,2)");
        builder.Property(x => x.CashExpenses).HasColumnType("decimal(18,2)");
        builder.Property(x => x.ExpectedCash).HasColumnType("decimal(18,2)");
        builder.Property(x => x.ActualCash).HasColumnType("decimal(18,2)");
        builder.Property(x => x.Difference).HasColumnType("decimal(18,2)");

        builder.Property(x => x.Notes).HasMaxLength(500);
        builder.Property(x => x.ClosedBy).HasMaxLength(150);

        // إغلاق واحد بس لكل يوم (قاعدة البيانات نفسها بتضمن ده)
        builder.HasIndex(x => x.BusinessDate).IsUnique();
    }
}