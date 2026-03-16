using Company.Apex.Infrastructure.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Company.Apex.Infrastructure.Data.Configurations;

public class UserPreferencesConfiguration : IEntityTypeConfiguration<UserPreferences>
{
    public void Configure(EntityTypeBuilder<UserPreferences> builder)
    {
        builder.ToTable("ApexUserPreferences");

        builder.HasKey(p => p.Id);

        builder.HasIndex(p => p.UserId)
               .IsUnique()
               .HasDatabaseName("IX_ApexUserPreferences_UserId");

        builder.Property(p => p.UserId)
               .IsRequired()
               .HasMaxLength(256);

        builder.Property(p => p.Theme)
               .IsRequired()
               .HasMaxLength(16)
               .HasDefaultValue("dark");

        builder.Property(p => p.Density)
               .IsRequired()
               .HasMaxLength(16)
               .HasDefaultValue("comfortable");

        builder.Property(p => p.FontSize)
               .IsRequired()
               .HasMaxLength(16)
               .HasDefaultValue("medium");

        builder.Property(p => p.SidebarOpen)
               .IsRequired()
               .HasDefaultValue(true);

        builder.Property(p => p.ReduceMotion)
               .IsRequired()
               .HasDefaultValue(false);

        builder.Property(p => p.UpdatedAt)
               .IsRequired()
               .HasDefaultValueSql("GETUTCDATE()");
    }
}
