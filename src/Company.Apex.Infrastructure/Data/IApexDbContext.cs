using Company.Apex.Infrastructure.Entities;
using Microsoft.EntityFrameworkCore;

namespace Company.Apex.Infrastructure.Data;

/// <summary>
/// Minimal DbContext interface required by the APEX infrastructure package.
///
/// Your application's DbContext must implement this interface so the
/// UserPreferencesController can resolve it without depending on your
/// concrete AppDbContext type.
///
/// Example:
///
///     public class AppDbContext : DbContext, IApexDbContext
///     {
///         public DbSet&lt;UserPreferences&gt; ApexUserPreferences { get; set; }
///
///         protected override void OnModelCreating(ModelBuilder builder)
///         {
///             base.OnModelCreating(builder);
///             builder.ApplyConfiguration(new UserPreferencesConfiguration());
///         }
///     }
///
/// </summary>
public interface IApexDbContext
{
    DbSet<UserPreferences> ApexUserPreferences { get; set; }

    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
