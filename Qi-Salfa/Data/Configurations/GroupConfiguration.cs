using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using QiSalfa.Models;

namespace QiSalfa.Data.Configurations;

public class GroupConfiguration : IEntityTypeConfiguration<Group>
{
    public void Configure(EntityTypeBuilder<Group> builder)
    {
        builder.HasKey(g => g.Id);

        builder.Property(g => g.Status).HasConversion<string>().HasMaxLength(30);
        builder.Property(g => g.LotteryRandomSeed).HasMaxLength(64);
        builder.Property(g => g.LotteryHash).HasMaxLength(64);
        builder.Property(g => g.CreatedByAdminId).IsRequired();

        builder.HasIndex(g => new { g.GroupTemplateId, g.GroupNumber }).IsUnique();
        builder.HasIndex(g => g.Status);

        builder.HasOne(g => g.GroupTemplate)
            .WithMany(t => t.Groups)
            .HasForeignKey(g => g.GroupTemplateId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(g => g.CreatedByAdmin)
            .WithMany()
            .HasForeignKey(g => g.CreatedByAdminId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(g => g.ClosedByAdmin)
            .WithMany()
            .HasForeignKey(g => g.ClosedByAdminId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
