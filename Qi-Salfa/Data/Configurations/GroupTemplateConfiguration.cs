using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using QiSalfa.Models;

namespace QiSalfa.Data.Configurations;

public class GroupTemplateConfiguration : IEntityTypeConfiguration<GroupTemplate>
{
    public void Configure(EntityTypeBuilder<GroupTemplate> builder)
    {
        builder.HasKey(t => t.Id);

        builder.Property(t => t.TotalAmount).HasPrecision(18, 2);
        builder.Property(t => t.MonthlyInstallment).HasPrecision(18, 2);

        builder.HasIndex(t => new { t.TotalAmount, t.DurationMonths }).IsUnique();
    }
}
