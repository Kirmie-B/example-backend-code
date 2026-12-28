using System.Runtime.Serialization;

namespace Garden.DataTransferObjects;

/// <summary>
/// Data transfer object for creating a new subsection type.
/// </summary>
[DataContract]
public class SubsectionTypeRequestDto
{
	/// <summary>
	/// Gets or sets the display name of the subsection type (e.g., "Walkway", "Raised Bed").
	/// </summary>
	[DataMember]
	public string Name { get; set; } = string.Empty;

	/// <summary>
	/// Gets or sets a full description of the subsection type with examples and characteristics.
	/// </summary>
	[DataMember]
	public string Description { get; set; } = string.Empty;
}
