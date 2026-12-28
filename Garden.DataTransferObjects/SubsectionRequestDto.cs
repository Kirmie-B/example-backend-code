using System.Runtime.Serialization;

namespace Garden.DataTransferObjects;

/// <summary>
/// Data transfer object for creating or updating a subsection (area) within a garden plot.
/// </summary>
[DataContract]
public class SubsectionRequestDto
{
	/// <summary>
	/// Gets or sets the unique identifier for this subsection using UUID.
	/// For new submissions, leave as default/null - the system will generate one.
	/// </summary>
	[DataMember]
	public Guid? Id { get; set; }

	/// <summary>
	/// Gets or sets the foreign key reference to the garden plot this subsection belongs to.
	/// Use GUID string representation (e.g., "12345678-1234-1234-1234-123456789012").
	/// </summary>
	[DataMember]
	public string GardenPlotIdPreferred { get; set; } = string.Empty;

	/// <summary>
	/// Gets or sets the foreign key reference to the subsection type (e.g., 1=Walkway, 2=Grass).
	/// </summary>
	[DataMember]
	public int SubsectionTypeId { get; set; }

	/// <summary>
	/// Gets or sets a descriptive name for this specific subsection area.
	/// Examples: "Northern Walkway", "East Raised Bed".
	/// </summary>
	[DataMember]
	public string Name { get; set; } = string.Empty;

	/// <summary>
	/// Gets or sets the Well-Known Text (WKT) POLYGON geometry representing the precise shape.
	/// Format: "POLYGON((x1 y1, x2 y2, x3 y3, x4 y4, x1 y1))"
	/// Coordinates should be relative to the garden plot bounds or local coordinate system.
	/// Example: "POLYGON((-10 5, 10 5, 10 -10, -10 -10, -10 5))"
	/// </summary>
	[DataMember]
	public string Geometry { get; set; } = string.Empty;

	/// <summary>
	/// Gets or sets the calculated or manually estimated area in square feet, or null if not yet known.
	/// </summary>
	[DataMember]
	public decimal? AreaSqft { get; set; }

	/// <summary>
	/// Gets or sets user-editable notes about this specific subsection area.
	/// </summary>
	[DataMember]
	public string? Notes { get; set; }

	/// <summary>
	/// Gets or sets user-editable description of this specific subsection area and its purpose.
	/// </summary>
	[DataMember]
	public string? Description { get; set; }
}
