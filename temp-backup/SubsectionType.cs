namespace Garden.Models;

/// <summary>
/// Represents a subsection type (area type) that can exist within garden plots.
/// Examples: Walkway, Grass, Dirt, Raised Bed, Pond, etc.
/// </summary>
public class SubsectionType
{
	/// <summary>
	/// Gets or sets the unique identifier for this subsection type.
	/// </summary>
	public int Id { get; set; }

	/// <summary>
	/// Gets or sets the display name of the subsection type (e.g., "Walkway", "Raised Bed").
	/// </summary>
	public string Name { get; set; } = string.Empty;

	/// <summary>
	/// Gets or sets a full description of the subsection type with examples and characteristics.
	/// </summary>
	public string Description { get; set; } = string.Empty;

	/// <summary>
	/// Gets or sets the UTC timestamp of when this subsection type was created.
	/// </summary>
	public DateTime Created { get; set; } = DateTime.UtcNow;

	/// <summary>
	/// Gets or sets the UTC timestamp of when this subsection type was last updated.
	/// </summary>
	public DateTime Updated { get; set; } = DateTime.UtcNow;
}
