# Company.Apex.Infrastructure

APEX Design System — .NET infrastructure package.

Provides the `UserPreferences` entity, EF Core configuration, REST controller,
and service registration for persisting APEX design system user preferences.

---

## Installation

```bash
dotnet add package Company.Apex.Infrastructure
```

> Requires `nuget.config` in the consuming project pointing at the APEXUI Azure Artifacts feed.
> See [Feed Setup](#feed-setup) below.

---

## Quick Start

### 1. Implement `IApexDbContext` on your DbContext

```csharp
using Company.Apex.Infrastructure.Data;
using Company.Apex.Infrastructure.Entities;
using Company.Apex.Infrastructure.Extensions;
using Microsoft.EntityFrameworkCore;

public class AppDbContext : DbContext, IApexDbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    // Required by IApexDbContext
    public DbSet<UserPreferences> ApexUserPreferences { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Applies APEX entity configuration (table name, indexes, defaults)
        modelBuilder.ApplyApexConfigurations();

        // ... your other entity configurations
    }
}
```

### 2. Register in Program.cs

```csharp
using Company.Apex.Infrastructure.Extensions;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("Default")));

// Register APEX infrastructure — one line
builder.Services.AddApexInfrastructure<AppDbContext>();

builder.Services.AddControllers();  // discovers UserPreferencesController automatically
```

### 3. Run the EF migration

```bash
dotnet ef migrations add AddApexUserPreferences
dotnet ef database update
```

This creates the `ApexUserPreferences` table.

### 4. Done

The following endpoints are now live:

```
GET  /api/preferences   → returns current user's preferences (or defaults)
PATCH /api/preferences  → partially updates current user's preferences
```

---

## API Reference

### `GET /api/preferences`

Returns the authenticated user's stored preferences.
If no record exists yet, returns defaults without creating a row.

**Response `200 OK`:**
```json
{
  "theme":        "dark",
  "density":      "comfortable",
  "fontSize":     "medium",
  "sidebarOpen":  true,
  "reduceMotion": false
}
```

---

### `PATCH /api/preferences`

Partially updates preferences. Only send the fields you want to change.

**Request body (all fields optional):**
```json
{
  "theme":        "light",
  "density":      "compact",
  "fontSize":     "medium",
  "sidebarOpen":  false,
  "reduceMotion": false
}
```

**Accepted values:**

| Field | Accepted values |
|---|---|
| `theme` | `"light"` \| `"dark"` \| `"system"` |
| `density` | `"compact"` \| `"comfortable"` \| `"spacious"` |
| `fontSize` | `"small"` \| `"medium"` \| `"large"` |
| `sidebarOpen` | `true` \| `false` |
| `reduceMotion` | `true` \| `false` |

**Response:** `204 No Content` on success, `400 Bad Request` if a value is invalid.

---

## What Gets Created

| Item | Details |
|---|---|
| Table | `ApexUserPreferences` |
| Index | `IX_ApexUserPreferences_UserId` (unique) |
| Controller | `UserPreferencesController` → `GET/PATCH /api/preferences` |
| Interface | `IApexDbContext` — implement on your AppDbContext |
| Extensions | `AddApexInfrastructure<T>()` for DI, `ApplyApexConfigurations()` for ModelBuilder |

---

## Authentication

The controller is decorated with `[Authorize]`. It resolves the current user
from `ClaimTypes.NameIdentifier` — the standard subject claim set by
Azure AD, OpenIdConnect, and most identity middleware.

No additional configuration is required if your app already uses
`builder.Services.AddAuthentication(...)`.

---

## Feed Setup

Add a `nuget.config` to the root of your consuming project:

```xml
<?xml version="1.0" encoding="utf-8"?>
<configuration>
  <packageSources>
    <clear />
    <add key="APEXUI"
         value="https://pkgs.dev.azure.com/YOUR_ORG/_packaging/APEXUI/v3/index.json" />
  </packageSources>
</configuration>
```

Replace `YOUR_ORG` with your Azure DevOps organisation name.

Developers authenticate via their existing Azure DevOps credentials.
In CI pipelines, the build service account authenticates automatically.

---

## Publishing a New Version

1. Bump `<Version>` in the `.csproj`
2. Merge to `main`
3. The Azure DevOps pipeline packs and pushes automatically

---

*Company.Apex.Infrastructure v1.0.0*
