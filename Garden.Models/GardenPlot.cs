using System;

namespace Garden.Models;

/// <summary>
/// Represents a garden plot location with GPS coordinates and orientation.
/// </summary>
public class GardenPlot
{
    /// <summary>
    /// Gets or sets the unique identifier for this garden plot.
    /// </summary>
    public Guid Id { get; set; }

    /// <summary>
    /// Gets or sets the display name of this garden plot location.
    /// Example: "Backyard", "Front Garden", "Main Garden"
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the total area size of the garden plot in square feet.
    /// This is a calculated value derived from subsection geometries, not required on creation.
    /// </summary>
    public decimal? TotalAreaSqFt { get; set; } = null!;

    /// <summary>
    /// Gets or sets the total area size of the garden plot in square feet (camelCase alias).
    /// </summary>
    public decimal? TotalAreaSqft 
    { 
        get => TotalAreaSqFt;
        set => TotalAreaSqFt = value; 
    }

    /// <summary>
    /// Gets or sets the angle (in degrees, 0-360 scale) from true north to reference direction.
    /// This allows garden layouts to be rectangular but rotated from cardinal directions.
    /// Example: 0° = true north is straight up on maps, 90° = east is right, 180° = south, 270° = west.
    /// </summary>
    public decimal? TrueNorthDegrees { get; set; }

    /// <summary>
    /// Gets or sets the angle (in degrees, 0-360 scale) from true north to reference direction.
    /// Alias for database compatibility.
    /// Example: 0° = true north is straight up on maps, 90° = east is right, 180° = south, 270° = west.
    /// </summary>
    public decimal? NorthDegrees 
    { 
        get => TrueNorthDegrees; 
        set => TrueNorthDegrees = value; 
    }

    /// <summary>
    /// Gets or sets the GPS latitude coordinate in decimal degrees.
    /// Positive values indicate northern hemisphere.
    /// Range: -90 to +90
    /// </summary>
    public decimal? Latitude { get; set; }

    /// <summary>
    /// Gets or sets the GPS longitude coordinate in decimal degrees.
    /// Positive values indicate east of prime meridian.
    /// Range: -180 to +180
    /// </summary>
    public decimal? Longitude { get; set; }

    /// <summary>
    /// Gets or sets user-editable notes about this garden plot location.
    /// Any additional information that might be useful for future use.
    /// </summary>
    public string? Notes { get; set; }

    /// <summary>
    /// Gets or sets a detailed description of this garden plot location.
    /// Can include context about the area, plants intended to grow, etc.
    /// </summary>
    public string? Description { get; set; }

    /// <summary>
    /// Gets or sets the UTC timestamp when this record was created.
    /// </summary>
    public DateTime Created { get; set; }

    /// <summary>
    /// Gets or sets the UTC timestamp of the last update to this record.
    /// </summary>
    public DateTime Updated { get; set; }
}
