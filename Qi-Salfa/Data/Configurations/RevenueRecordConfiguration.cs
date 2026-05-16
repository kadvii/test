using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using QiSalfa.Models;

namespace QiSalfa.Data.Configurations;

public class RevenueRecordConfiguration : IEntityTypeConfiguration<RevenueRecord>
{
    public void Configure(EntityTypeBuilder<RevenueRecord> builder)
    {
        builder.HasKey(r => r.Id);

        builder.Property(r => r.Amount).HasPrecision(18, 2);

        builder.HasIndex(r => r.PaymentScheduleId).IsUnique();
        builder.HasIndex(r => r.PeriodMonth);

        builder.HasOne(r => r.PaymentSchedule)
            .WithOne(p => p.RevenueRecord)
            .HasForeignKey<RevenueRecord>(r => r.PaymentScheduleId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
