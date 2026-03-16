using Company.Apex.Infrastructure.Controllers;
using Company.Apex.Infrastructure.Data;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.AspNetCore.Mvc;

namespace Company.Apex.Infrastructure.Extensions;

/// <summary>
/// Extension methods for registering APEX infrastructure services.
/// </summary>
public static class ServiceCollectionExtensions
{
    /// <summary>
    /// Registers APEX infrastructure services.
    ///
    /// Call this in Program.cs after registering your DbContext:
    ///
    ///     builder.Services.AddDbContext&lt;AppDbContext&gt;(...);
    ///     builder.Services.AddControllers()
    ///                     .AddApexInfrastructure&lt;AppDbContext&gt;();
    ///
    /// This method registers IApexDbContext and adds the APEX library assembly
    /// as an application part so MVC discovers UserPreferencesController.
    ///
    /// Your AppDbContext must implement IApexDbContext:
    ///
    ///     public class AppDbContext : DbContext, IApexDbContext
    ///     {
    ///         public DbSet&lt;UserPreferences&gt; ApexUserPreferences { get; set; }
    ///         ...
    ///     }
    /// </summary>
    /// <typeparam name="TContext">
    /// Your application's DbContext type, which must implement IApexDbContext.
    /// </typeparam>
    public static IMvcBuilder AddApexInfrastructure<TContext>(
        this IMvcBuilder mvcBuilder)
        where TContext : class, IApexDbContext
    {
        // Register IApexDbContext so the controller can resolve it
        // without depending on the concrete TContext type
        mvcBuilder.Services.AddScoped<IApexDbContext>(sp => sp.GetRequiredService<TContext>());

        // Ensure MVC discovers UserPreferencesController from this library assembly
        mvcBuilder.AddApplicationPart(typeof(UserPreferencesController).Assembly);

        return mvcBuilder;
    }
}
