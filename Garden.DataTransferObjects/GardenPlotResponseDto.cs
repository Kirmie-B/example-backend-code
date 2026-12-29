using System.Runtime.Serialization;

namespace Garden.DataTransferObjects;

/// <summary>
/// Data transfer object for garden plot responses.
/// </summary>
[DataContract]
public class GardenPlotResponseDto
{
	/// <summary>
	/// The unique identifier for the garden plot using UUID.
	/// </summary>
	[DataMember]
	public Guid Id { get; set; }

	/// <summary>
	/// The display name of the garden plot location.
	/// </summary>
	[DataMember]
	public string Name { get; set; }

	/// <summary>
	/// The total area size of the garden plot in square feet, or null if not known.
	/// </summary>
	[DataMember]
	public decimal? TotalAreaSquareFoot { get; set; }

	/// <summary>
	/// The angle from true north to reference direction for orienting the garden layout.
	/// Null if not set.
	/// </summary>
	[DataMember]
	public decimal? TrueNorthDegrees { get; set; }

	/// <summary>
	/// The GPS latitude coordinate in decimal degrees, or null if not provided.
	/// </summary>
	[DataMember]
	public decimal? Latitude { get; set; }

	/// <summary>
	/// The GPS longitude coordinate in decimal degrees, or null if not provided.
	/// </summary>
	[DataMember]
	public decimal? Longitude { get; set; }

	/// <summary>
	/// User-editable notes about this garden plot location, or null if none.
	/// </summary>
	[DataMember]
	public string? Notes { get; set; }

	/// <summary>
	/// User-editable description of this garden plot location and its characteristics, or null if none.
	/// </summary>
	[DataMember]
	public string? Description { get; set; }

	/// <summary>
	/// The UTC timestamp of when this garden plot was created.
	/// </summary>
	[DataMember]
	public DateTime Created { get; set; } = DateTime.UtcNow;

	/// <summary>
	/// The UTC timestamp of when this garden plot was last updated.
	/// </summary>
	[DataMember]
	public DateTime Updated { get; set; } = DateTime.UtcNow;
}
