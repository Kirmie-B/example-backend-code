using System.Runtime.Serialization;

namespace Garden.DataTransferObjects;

/// <summary>
/// Data transfer object for subsection (area within a garden plot) responses.
/// </summary>
[DataContract]
public class SubsectionResponseDto
{
	/// <summary>
	/// The unique identifier for the subsection using UUID.
	/// </summary>
	[DataMember]
	public Guid Id { get; set; }

	/// <summary>
	/// The unique identifier of the garden plot that this subsection belongs to.
	/// </summary>
	[DataMember]
	public Guid GardenPlotIdPreferred { get; set; }

	/// <summary>
	/// The ID of the subsection type that describes this area (e.g., 1=Walkway, 2=Grass).
	/// </summary>
	[DataMember]
	public int SubsectionTypeId { get; set; }

	/// <summary>
	/// The descriptive name for this specific subsection area (e.g., "Northern Walkway").
	/// </summary>
	[DataMember]
	public string Name { get; set; } = string.Empty;

	/// <summary>
	/// The Well-Known Text (WKT) POLYGON geometry representing the precise shape and placement.
	/// </summary>
	[DataMember]
	public string Geometry { get; set; } = string.Empty;

	/// <summary>
	/// The calculated or manually estimated area in square feet, or null if not yet known.
	/// </summary>
	[DataMember]
	public decimal? AreaSquareFoot { get; set; }

	/// <summary>
	/// User-editable notes about this subsection, or null if none.
	/// </summary>
	[DataMember]
	public string? Notes { get; set; }

	/// <summary>
	/// User-editable description of this subsection and its purpose, or null if none.
	/// </summary>
	[DataMember]
	public string? Description { get; set; }

	/// <summary>
	/// The UTC timestamp of when this subsection was created.
	/// </summary>
	[DataMember]
	public DateTime Created { get; set; }

	/// <summary>
	/// The UTC timestamp of when this subsection was last updated.
	/// </summary>
	[DataMember]
	public DateTime Updated { get; set; }
}
