using System.Runtime.Serialization;

namespace Garden.DataTransferObjects;

/// <summary>
/// Data transfer object for subsection type responses.
/// </summary>
[DataContract]
public class SubsectionTypeResponseDto
{
	/// <summary>
	/// The unique identifier for the subsection type.
	/// </summary>
	[DataMember]
	public int Id { get; set; }

	/// <summary>
	/// The display name of the subsection type.
	/// </summary>
	[DataMember]
	public string Name { get; set; }

	/// <summary>
	/// A full description of the subsection type with examples and characteristics.
	/// </summary>
	[DataMember]
	public string Description { get; set; }

	/// <summary>
	/// The UTC timestamp of when this subsection type was created.
	/// </summary>
	[DataMember]
	public DateTime Created { get; set; } = DateTime.UtcNow;

	/// <summary>
	/// The UTC timestamp of when this subsection type was last updated.
	/// </summary>
	[DataMember]
	public DateTime Updated { get; set; } = DateTime.UtcNow;
}
