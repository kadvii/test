using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using QiSalfa.Models;
using QiSalfa.Models.Enums;

namespace QiSalfa.Data.Configurations;

public class SalfaUserConfiguration : IEntityTypeConfiguration<SalfaUser>
{
    public void Configure(EntityTypeBuilder<SalfaUser> builder)
    {
        builder.HasKey(u => u.Id);

        builder.Property(u => u.SuperQiUserId).HasMaxLength(128).IsRequired();
        builder.HasIndex(u => u.SuperQiUserId).IsUnique().HasFilter("\"SuperQiUserId\" <> ''");

        builder.Property(u => u.FullName).HasMaxLength(200).IsRequired();
        builder.Property(u => u.PhoneNumber).HasMaxLength(20).IsRequired();
        builder.Property(u => u.SalaryAmount).HasPrecision(18, 2);
        builder.Property(u => u.AccountStatus).HasConversion<string>().HasMaxLength(20);
        builder.Property(u => u.RestrictionReason).HasMaxLength(500);

        builder.HasIndex(u => u.AppUserId).IsUnique().HasFilter("\"AppUserId\" IS NOT NULL");
        builder.HasOne(u => u.AppUser)
            .WithMany()
            .HasForeignKey(u => u.AppUserId)
            .OnDelete(DeleteBehavior.SetNull);
    }
}
