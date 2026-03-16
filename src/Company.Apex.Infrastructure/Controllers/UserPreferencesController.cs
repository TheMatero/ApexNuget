using System.Security.Claims;
using Company.Apex.Infrastructure.Data;
using Company.Apex.Infrastructure.DTOs;
using Company.Apex.Infrastructure.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Company.Apex.Infrastructure.Controllers;

/// <summary>
/// REST controller for per-user APEX design system preferences.
///
/// Routes:
///   GET  /api/preferences        — Returns the current user's preferences (or defaults)
///   PATCH /api/preferences       — Partially updates the current user's preferences
///
/// The controller resolves the current user from ClaimTypes.NameIdentifier
/// (the standard Azure AD / identity provider subject claim).
///
/// Registration:
///   Call builder.Services.AddApexInfrastructure() in Program.cs —
///   this controller is discovered automatically via AddControllersWithViews()
///   or AddControllers() as long as the assembly is referenced.
/// </summary>
[ApiController]
[Route("api/preferences")]
[Authorize]
public class UserPreferencesController : ControllerBase
{
    private readonly IApexDbContext _db;

    public UserPreferencesController(IApexDbContext db)
    {
        _db = db;
    }

    private string CurrentUserId =>
        User.FindFirstValue(ClaimTypes.NameIdentifier)
        ?? throw new UnauthorizedAccessException("No NameIdentifier claim found on the current principal.");

    /// <summary>
    /// Returns the current user's preferences.
    /// If no record exists yet, returns the default values without persisting them.
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(UserPreferencesDto), 200)]
    public async Task<ActionResult<UserPreferencesDto>> Get(CancellationToken ct)
    {
        var prefs = await _db.ApexUserPreferences
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.UserId == CurrentUserId, ct);

        return Ok(MapToDto(prefs ?? new UserPreferences()));
    }

    /// <summary>
    /// Partially updates the current user's preferences.
    /// Only non-null fields in the request body are applied.
    /// Creates a new record if one does not yet exist.
    /// </summary>
    [HttpPatch]
    [ProducesResponseType(204)]
    [ProducesResponseType(400)]
    public async Task<IActionResult> Patch(
        [FromBody] PreferencesPatchDto patch,
        CancellationToken ct)
    {
        // Normalise string values to lowercase so "Dark" and "dark" are both accepted
        patch.Theme    = patch.Theme?.ToLowerInvariant();
        patch.Density  = patch.Density?.ToLowerInvariant();
        patch.FontSize = patch.FontSize?.ToLowerInvariant();

        if (!IsValidPatch(patch, out var validationError))
            return BadRequest(validationError);

        var prefs = await _db.ApexUserPreferences
            .FirstOrDefaultAsync(p => p.UserId == CurrentUserId, ct);

        if (prefs is null)
        {
            prefs = new UserPreferences { UserId = CurrentUserId };
            _db.ApexUserPreferences.Add(prefs);
        }

        // Apply only the fields that were sent
        if (patch.Theme        is not null) prefs.Theme        = patch.Theme;
        if (patch.Density      is not null) prefs.Density      = patch.Density;
        if (patch.FontSize     is not null) prefs.FontSize     = patch.FontSize;
        if (patch.SidebarOpen  is not null) prefs.SidebarOpen  = patch.SidebarOpen.Value;
        if (patch.ReduceMotion is not null) prefs.ReduceMotion = patch.ReduceMotion.Value;

        prefs.UpdatedAt = DateTime.UtcNow;

        await _db.SaveChangesAsync(ct);

        return NoContent();
    }

    // ── Helpers ──────────────────────────────────────────────────────────────

    private static UserPreferencesDto MapToDto(UserPreferences p) => new()
    {
        Theme        = p.Theme,
        Density      = p.Density,
        FontSize     = p.FontSize,
        SidebarOpen  = p.SidebarOpen,
        ReduceMotion = p.ReduceMotion,
    };

    private static readonly string[] ValidThemes    = ["light", "dark", "system"];
    private static readonly string[] ValidDensities = ["compact", "comfortable", "spacious"];
    private static readonly string[] ValidFontSizes = ["small", "medium", "large"];

    private static bool IsValidPatch(PreferencesPatchDto patch, out string? error)
    {
        if (patch.Theme    is not null && !ValidThemes.Contains(patch.Theme))
        { error = $"Invalid theme '{patch.Theme}'. Must be one of: {string.Join(", ", ValidThemes)}."; return false; }

        if (patch.Density  is not null && !ValidDensities.Contains(patch.Density))
        { error = $"Invalid density '{patch.Density}'. Must be one of: {string.Join(", ", ValidDensities)}."; return false; }

        if (patch.FontSize is not null && !ValidFontSizes.Contains(patch.FontSize))
        { error = $"Invalid fontSize '{patch.FontSize}'. Must be one of: {string.Join(", ", ValidFontSizes)}."; return false; }

        error = null;
        return true;
    }
}
