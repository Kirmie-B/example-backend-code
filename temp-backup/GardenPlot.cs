namespace Garden.Models;

/// <summary>
/// Represents a garden location or plot such as backyard, front yard, main garden, etc.
/// Stores GPS coordinates and reference direction for true north to enable precise sun calculations.
/// </summary>
public class GardenPlot
{
	/// <summary>
	/// Gets or sets the unique identifier for this garden plot using UUID.
	/// </summary>
	public Guid Id { get; set; }

	/// <summary>
	/// Gets or sets the display name of the garden plot location (e.g., "Backyard", "Front Garden").
	/// </summary>
	public string Name { get; set; } = string.Empty;

	/// <summary>
	/// Gets or sets the total area size of the garden plot in square feet.
	/// Use null if not precisely known or easily measurable.
	/// </summary>
	public decimal? TotalAreaSqft { get; set; }

	/// <summary>
	/// Gets or sets the angle (in degrees, 0-360) from true north to reference direction.
	/// This allows garden layouts to be rectangular but rotated from cardinal directions.
	/// Example: 0° = true north is straight up on maps, 90° = east is right, 180° = south, 270° = west.
	/// </summary>
	public decimal? TrueNorthDegrees { get; set; }

	/// <summary>
	/// Gets or sets the GPS latitude coordinate in decimal degrees.
	/// Positive values indicate northern hemisphere.
	/// </summary>
	public decimal? Latitude { get; set; }

	/// <summary>
	/// Gets or sets the GPS longitude coordinate in decimal degrees.
	/// Positive values indicate east of prime meridian.
	/// </summary>
	public decimal? Longitude { get; set; }

	/// <summary>
	/// Gets or sets user-editable notes about this garden plot location.
	/// </summary>
	public string? Notes { get; set; }

	/// <summary>
	/// Gets or sets user-editable description of this garden plot location and its characteristics.
	/// </summary>
	public string? Description { get; set; }

	/// <summary>
	/// Gets or sets the UTC timestamp of when this garden plot was created.
	/// </summary>
	public DateTime Created { get; set; } = DateTime.UtcNow;

	/// <summary>
	/// Gets or sets the UTC timestamp of when this garden plot was last updated.
	/// </summary>
	public DateTime Updated { get; set; } = DateTime.UtcNow;
}
