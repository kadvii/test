using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using QiSalfa.Models;

namespace QiSalfa.Data.Configurations;

public class GroupMembershipConfiguration : IEntityTypeConfiguration<GroupMembership>
{
    public void Configure(EntityTypeBuilder<GroupMembership> builder)
    {
        builder.HasKey(m => m.Id);

        builder.Property(m => m.ConfirmationStatus).HasConversion<string>().HasMaxLength(20);
        builder.Property(m => m.ExitReason).HasMaxLength(500);
        builder.Property(m => m.PayoutTransactionRef).HasMaxLength(200);

        builder.HasIndex(m => new { m.GroupId, m.SalfaUserId }).IsUnique();
        builder.HasIndex(m => m.SalfaUserId);

        // Partial unique index: no two members share the same lottery position within a group
        builder.HasIndex(m => new { m.GroupId, m.LotteryPosition })
            .IsUnique()
            .HasFilter("\"LotteryPosition\" IS NOT NULL");

        builder.HasOne(m => m.Group)
            .WithMany(g => g.Memberships)
            .HasForeignKey(m => m.GroupId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(m => m.SalfaUser)
            .WithMany(u => u.Memberships)
            .HasForeignKey(m => m.SalfaUserId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
