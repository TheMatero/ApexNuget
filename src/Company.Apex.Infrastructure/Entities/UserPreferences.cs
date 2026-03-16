using System.ComponentModel.DataAnnotations;

namespace Company.Apex.Infrastructure.Entities;

/// <summary>
/// Stores per-user UI preferences for the APEX design system.
/// Persisted server-side so preferences roam across devices and sessions.
/// </summary>
public class UserPreferences
{
    public int Id { get; set; }

    /// <summary>
    /// The identity provider subject claim (e.g. Azure AD object ID).
    /// Populated from ClaimTypes.NameIdentifier.
    /// </summary>
    [Required]
    [MaxLength(256)]
    public string UserId { get; set; } = string.Empty;

    /// <summary>
    /// UI colour scheme. Accepted values: "light" | "dark" | "system"
    /// </summary>
    [MaxLength(16)]
    public string Theme { get; set; } = "dark";

    /// <summary>
    /// AG Grid row density. Accepted values: "compact" | "comfortable" | "spacious"
    /// </summary>
    [MaxLength(16)]
    public string Density { get; set; } = "comfortable";

    /// <summary>
    /// Base font size scale. Accepted values: "small" | "medium" | "large"
    /// </summary>
    [MaxLength(16)]
    public string FontSize { get; set; } = "medium";

    /// <summary>
    /// Whether the navigation sidebar is expanded.
    /// </summary>
    public bool SidebarOpen { get; set; } = true;

    /// <summary>
    /// Honour prefers-reduced-motion — suppresses CSS transitions and animations.
    /// </summary>
    public bool ReduceMotion { get; set; } = false;

    /// <summary>
    /// Last updated timestamp (UTC). Set explicitly by the service layer on every write;
    /// the DB column default (GETUTCDATE()) handles the initial insert value.
    /// </summary>
    public DateTime UpdatedAt { get; set; }
}
