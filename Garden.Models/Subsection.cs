namespace Garden.Models;

/// <summary>
/// Represents an individual subsection (area) within a garden plot.
/// Each subsection has complex polygonal geometry defining its precise placement.
/// </summary>
public class Subsection
{
	/// <summary>
	/// Gets or sets the unique identifier for this subsection using UUID.
	/// </summary>
	public Guid Id { get; set; }

	/// <summary>
	/// Gets or sets the foreign key reference to the garden plot this subsection belongs to.
	/// Use the GardenPlot service/repository to load the full GardenPlot object.
	/// </summary>
	public Guid GardenPlotIdPreferred { get; set; }

	/// <summary>
	/// Gets or sets the foreign key reference to the subsection type (e.g., Walkway, Raised Bed).
	/// </summary>
	public int SubsectionTypeId { get; set; }

	/// <summary>
	/// Gets or sets a descriptive name for this specific subsection area.
	/// Examples: "Northern Walkway", "East Raised Bed".
	/// </summary>
	public string Name { get; set; } = string.Empty;

	/// <summary>
	/// Gets or sets the Well-Known Text (WKT) POLYGON geometry representing the precise shape and placement.
	/// Format: POLYGON((x1 y1, x2 y2, x3 y3, x4 y4, x1 y1))
	/// Coordinates should match the same reference system used for latitude/longitude of parent plot.
	/// Note: This stores coordinates relative to the garden plot bounds or local coordinate system.
	/// </summary>
	public string Geometry { get; set; } = string.Empty;

	/// <summary>
	/// Gets or sets the calculated or manually estimated area of this subsection in square feet.
	/// Use null if not yet calculated.
	/// </summary>
	public decimal? AreaSquareFoot { get; set; }

	/// <summary>
	/// Gets or sets user-editable notes about this specific subsection area.
	/// </summary>
	public string? Notes { get; set; }

	/// <summary>
	/// Gets or sets user-editable description of this specific subsection area and its purpose.
	/// </summary>
	public string? Description { get; set; }

	/// <summary>
	/// Gets or sets the UTC timestamp of when this subsection was created.
	/// </summary>
	public DateTime Created { get; set; } = DateTime.UtcNow;

	/// <summary>
	/// Gets or sets the UTC timestamp of when this subsection was last updated.
	/// </summary>
	public DateTime Updated { get; set; } = DateTime.UtcNow;
}
