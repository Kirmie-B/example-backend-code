using Garden.Models;

namespace Garden.Services.Interfaces;

/// <summary>
/// Service interface for subsection business operations.
/// </summary>
public interface ISubsectionService
{
    /// <summary>
    /// Get all subsections.
    /// </summary>
    /// <returns>A list of all subsections.</returns>
    Task<List<Subsection>> GetAllAsync();

    /// <summary>
    /// Get a subsection by ID.
    /// </summary>
    /// <param name="id">The UUID of the subsection to look for.</param>
    /// <returns>The subsection or null if not found.</returns>
    Task<Subsection?> GetByIdAsync(Guid id);

    /// <summary>
    /// Get subsections by garden plot and subsection type.
    /// </summary>
    /// <param name="gardenPlotId">The UUID of the garden plot to filter by.</param>
    /// <param name="subsectionTypeId">The ID of the subsection type to filter by.</param>
    /// <returns>A list of subsections matching both filters.</returns>
    Task<List<Subsection>> GetByIdGardenPlotTypeAsync(Guid gardenPlotId, int subsectionTypeId);

    /// <summary>
    /// Get subsection by geometry.
    /// </summary>
    /// <param name="geometry">The WKT geometry string to search for.</param>
    /// <returns>The subsection if found, otherwise null.</returns>
    Task<Subsection?> GetByGeometryAsync(string geometry);

    /// <summary>
    /// Count subsections by garden plot ID.
    /// </summary>
    /// <param name="gardenPlotId">The UUID of the garden plot to count for.</param>
    /// <returns>The count of subsections for the given garden plot.</returns>
    Task<int> CountByGardenPlotIdAsync(Guid gardenPlotId);

    /// <summary>
    /// Create a new subsection.
    /// </summary>
    /// <param name="subsection">The subsection to create.</param>
    /// <returns>The created subsection including its timestamps.</returns>
    Task<Subsection> CreateAsync(Subsection subsection);

    /// <summary>
    /// Update an existing subsection.
    /// </summary>
    /// <param name="subsection">The subsection containing the updated data.</param>
    /// <returns>The updated subsection or null if it does not exist.</returns>
    Task<Subsection?> UpdateAsync(Subsection subsection);

    /// <summary>
    /// Delete a subsection.
    /// </summary>
    /// <param name="id">The UUID of the subsection to delete.</param>
    /// <returns>True if deleted successfully, false otherwise.</returns>
    Task<bool> DeleteAsync(Guid id);
}
