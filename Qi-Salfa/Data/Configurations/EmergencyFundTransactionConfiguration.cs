using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using QiSalfa.Models;

namespace QiSalfa.Data.Configurations;

public class EmergencyFundTransactionConfiguration : IEntityTypeConfiguration<EmergencyFundTransaction>
{
    public void Configure(EntityTypeBuilder<EmergencyFundTransaction> builder)
    {
        builder.HasKey(e => e.Id);

        builder.Property(e => e.Type).HasConversion<string>().HasMaxLength(20);
        builder.Property(e => e.Amount).HasPrecision(18, 2);
        builder.Property(e => e.Notes).HasMaxLength(500);

        builder.HasIndex(e => e.OccurredAt);
        builder.HasIndex(e => e.Type);

        builder.HasOne(e => e.RelatedPaymentSchedule)
            .WithMany(p => p.EmergencyFundTransactions)
            .HasForeignKey(e => e.RelatedPaymentScheduleId)
            .OnDelete(DeleteBehavior.SetNull);

        builder.HasOne(e => e.DefaultCase)
            .WithMany(d => d.EmergencyFundTransactions)
            .HasForeignKey(e => e.DefaultCaseId)
            .OnDelete(DeleteBehavior.SetNull);

        builder.HasOne(e => e.RecordedByAdmin)
            .WithMany()
            .HasForeignKey(e => e.RecordedByAdminId)
            .OnDelete(DeleteBehavior.SetNull);
    }
}
