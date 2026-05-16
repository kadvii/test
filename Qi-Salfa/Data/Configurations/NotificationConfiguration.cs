using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using QiSalfa.Models;

namespace QiSalfa.Data.Configurations;

public class NotificationConfiguration : IEntityTypeConfiguration<Notification>
{
    public void Configure(EntityTypeBuilder<Notification> builder)
    {
        builder.HasKey(n => n.Id);

        builder.Property(n => n.Type).HasConversion<string>().HasMaxLength(50);
        builder.Property(n => n.Title).HasMaxLength(200).IsRequired();
        builder.Property(n => n.Body).HasMaxLength(1000).IsRequired();

        builder.HasIndex(n => new { n.SalfaUserId, n.IsRead });
        builder.HasIndex(n => n.CreatedAt);

        builder.HasOne(n => n.SalfaUser)
            .WithMany(u => u.Notifications)
            .HasForeignKey(n => n.SalfaUserId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(n => n.RelatedGroup)
            .WithMany(g => g.Notifications)
            .HasForeignKey(n => n.RelatedGroupId)
            .OnDelete(DeleteBehavior.SetNull);

        builder.HasOne(n => n.RelatedPaymentSchedule)
            .WithMany()
            .HasForeignKey(n => n.RelatedPaymentScheduleId)
            .OnDelete(DeleteBehavior.SetNull);

        builder.HasOne(n => n.RelatedDefaultCase)
            .WithMany()
            .HasForeignKey(n => n.RelatedDefaultCaseId)
            .OnDelete(DeleteBehavior.SetNull);
    }
}
