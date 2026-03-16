using Company.Apex.Infrastructure.Data.Configurations;
using Microsoft.EntityFrameworkCore;

namespace Company.Apex.Infrastructure.Extensions;

/// <summary>
/// Extension methods for ModelBuilder to apply APEX entity configurations.
/// </summary>
public static class ModelBuilderExtensions
{
    /// <summary>
    /// Applies the APEX entity type configurations to the model.
    ///
    /// Call this in your AppDbContext.OnModelCreating():
    ///
    ///     protected override void OnModelCreating(ModelBuilder modelBuilder)
    ///     {
    ///         base.OnModelCreating(modelBuilder);
    ///         modelBuilder.ApplyApexConfigurations();
    ///         // ... your other configurations
    ///     }
    ///
    /// This registers:
    ///   - UserPreferences → table "ApexUserPreferences"
    /// </summary>
    public static ModelBuilder ApplyApexConfigurations(this ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfiguration(new UserPreferencesConfiguration());
        return modelBuilder;
    }
}
