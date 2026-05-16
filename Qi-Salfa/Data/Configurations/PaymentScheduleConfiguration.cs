using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using QiSalfa.Models;

namespace QiSalfa.Data.Configurations;

public class PaymentScheduleConfiguration : IEntityTypeConfiguration<PaymentSchedule>
{
    public void Configure(EntityTypeBuilder<PaymentSchedule> builder)
    {
        builder.HasKey(p => p.Id);

        builder.Property(p => p.Status).HasConversion<string>().HasMaxLength(20);
        builder.Property(p => p.BaseInstallment).HasPrecision(18, 2);
        builder.Property(p => p.PlatformFee).HasPrecision(18, 2);
        builder.Property(p => p.EmergencyFundContribution).HasPrecision(18, 2);
        builder.Property(p => p.TotalChargedToUser).HasPrecision(18, 2);
        builder.Property(p => p.TransactionRef).HasMaxLength(200);
        builder.Property(p => p.FailureReason).HasMaxLength(500);
        builder.Property(p => p.Notes).HasMaxLength(1000);

        // Hot index for the payment processing background job
        builder.HasIndex(p => new { p.Status, p.DueDate });
        builder.HasIndex(p => p.GroupMembershipId);

        builder.HasOne(p => p.GroupMembership)
            .WithMany(m => m.PaymentSchedules)
            .HasForeignKey(p => p.GroupMembershipId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
