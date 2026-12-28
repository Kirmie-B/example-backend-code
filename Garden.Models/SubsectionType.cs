namespace Garden.Models;

/// <summary>
/// Represents a subsection type for garden plots.
/// </summary>
public class SubsectionType
{
    /// <summary>
    /// Gets or sets the unique identifier for this subsection type.
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Gets or sets the display name of this subsection type.
    /// </summary>
    public string Name { get; set; } = null!;

    /// <summary>
    /// Gets or sets the description of this subsection type.
    /// </summary>
    public string Description { get; set; } = null!;

    /// <summary>
    /// Gets or sets when this record was created.
    /// </summary>
    public DateTime Created { get; set; }

    /// <summary>
    /// Gets or sets when this record was last updated.
    /// </summary>
    public DateTime Updated { get; set; }
}
