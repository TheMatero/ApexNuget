namespace Company.Apex.Infrastructure.DTOs;

/// <summary>
/// Full preferences response returned by GET /api/preferences.
/// Mirrors the UserPreferences entity but excludes internal fields.
/// </summary>
public class UserPreferencesDto
{
    public string Theme        { get; set; } = "dark";
    public string Density      { get; set; } = "comfortable";
    public string FontSize     { get; set; } = "medium";
    public bool   SidebarOpen  { get; set; } = true;
    public bool   ReduceMotion { get; set; } = false;
}

/// <summary>
/// Partial update payload for PATCH /api/preferences.
/// Only fields that are non-null will be applied — all others are left unchanged.
/// </summary>
public class PreferencesPatchDto
{
    /// <summary>Accepted values: "light" | "dark" | "system"</summary>
    public string? Theme        { get; set; }

    /// <summary>Accepted values: "compact" | "comfortable" | "spacious"</summary>
    public string? Density      { get; set; }

    /// <summary>Accepted values: "small" | "medium" | "large"</summary>
    public string? FontSize     { get; set; }

    public bool?   SidebarOpen  { get; set; }
    public bool?   ReduceMotion { get; set; }
}
