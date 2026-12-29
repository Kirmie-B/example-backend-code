using System.Runtime.Serialization;

namespace Garden.DataTransferObjects;

/// <summary>
/// Data transfer object for creating a new garden plot.
/// </summary>
[DataContract]
public class GardenPlotRequestDto
{
	/// <summary>
	/// Gets or sets the display name of the garden plot location (e.g., "Backyard", "Front Garden").
	/// </summary>
	[DataMember]
	public string Name { get; set; } = string.Empty;

	/// <summary>
	/// Gets or sets the total area size of the garden plot in square feet.
	/// Use null if not precisely known or easily measurable.
	/// </summary>
	[DataMember]
	public decimal? TotalAreaSquareFoot { get; set; }

	/// <summary>
	/// Gets or sets the angle (in degrees, 0-360) from true north to reference direction.
	/// This allows garden layouts to be rectangular but rotated from cardinal directions.
	/// Example: 0° = true north is straight up on maps, 90° = east is right, 180° = south, 270° = west.
	/// </summary>
	[DataMember]
	public decimal? TrueNorthDegrees { get; set; }

	/// <summary>
	/// Gets or sets the GPS latitude coordinate in decimal degrees.
	/// Positive values indicate northern hemisphere.
	/// </summary>
	[DataMember]
	public decimal? Latitude { get; set; }

	/// <summary>
	/// Gets or sets the GPS longitude coordinate in decimal degrees.
	/// Positive values indicate east of prime meridian.
	/// </summary>
	[DataMember]
	public decimal? Longitude { get; set; }

	/// <summary>
	/// Gets or sets user-editable notes about this garden plot location.
	/// </summary>
	[DataMember]
	public string? Notes { get; set; }

	/// <summary>
	/// Gets or sets user-editable description of this garden plot location and its characteristics.
	/// </summary>
	[DataMember]
	public string? Description { get; set; }
}
