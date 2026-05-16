using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using QiSalfa.Models;

namespace QiSalfa.Data.Configurations;

public class DefaultCaseConfiguration : IEntityTypeConfiguration<DefaultCase>
{
    public void Configure(EntityTypeBuilder<DefaultCase> builder)
    {
        builder.HasKey(d => d.Id);

        builder.Property(d => d.Status).HasConversion<string>().HasMaxLength(20);
        builder.Property(d => d.Resolution).HasConversion<string>().HasMaxLength(30);
        builder.Property(d => d.AdminNotes).HasMaxLength(2000);

        builder.HasIndex(d => d.PaymentScheduleId).IsUnique();
        builder.HasIndex(d => d.Status);
        builder.HasIndex(d => d.SalfaUserId);

        // ActionLog stored as a JSON column — append-only, no separate table needed
        builder.OwnsMany(d => d.ActionLog, a =>
        {
            a.ToJson();
            a.Property(x => x.AdminId).HasMaxLength(450);
            a.Property(x => x.Action).HasMaxLength(200);
            a.Property(x => x.Notes).HasMaxLength(1000);
        });

        builder.HasOne(d => d.PaymentSchedule)
            .WithOne(p => p.DefaultCase)
            .HasForeignKey<DefaultCase>(d => d.PaymentScheduleId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(d => d.SalfaUser)
            .WithMany()
            .HasForeignKey(d => d.SalfaUserId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(d => d.GroupMembership)
            .WithMany(m => m.DefaultCases)
            .HasForeignKey(d => d.GroupMembershipId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(d => d.ResolvedByAdmin)
            .WithMany()
            .HasForeignKey(d => d.ResolvedByAdminId)
            .OnDelete(DeleteBehavior.SetNull);
    }
}
