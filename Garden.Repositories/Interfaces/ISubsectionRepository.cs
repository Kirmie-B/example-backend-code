using System.Data;
using Garden.Models;

namespace Garden.Repositories.Interfaces;

/// <summary>
/// Repository interface for subsection data access.
/// </summary>
public interface ISubsectionRepository
{
    /// <summary>
    /// Get all subsections.
    /// </summary>
    /// <param name="dbTransaction">The database transaction to use.</param>
    /// <returns>A list of all subsections.</returns>
    Task<List<Subsection>> GetAllAsync(IDbTransaction dbTransaction);

    /// <summary>
    /// Get a subsection by ID.
    /// </summary>
    /// <param name="id">The UUID of the subsection to retrieve.</param>
    /// <param name="dbTransaction">The database transaction to use.</param>
    /// <returns>The subsection or null if not found.</returns>
    Task<Subsection?> GetByIdAsync(Guid id, IDbTransaction dbTransaction);

    /// <summary>
    /// Get subsections by garden plot and subsection type.
    /// </summary>
    /// <param name="gardenPlotId">The UUID of the garden plot to filter by.</param>
    /// <param name="subsectionTypeId">The ID of the subsection type to filter by.</param>
    /// <param name="dbTransaction">The database transaction to use.</param>
    /// <returns>A list of subsections matching both filters.</returns>
    Task<List<Subsection>> GetByIdGardenPlotTypeAsync(Guid gardenPlotId, int subsectionTypeId, IDbTransaction dbTransaction);

    /// <summary>
    /// Get subsection by geometry.
    /// </summary>
    /// <param name="geometry">The WKT geometry string to search for.</param>
    /// <param name="dbTransaction">The database transaction to use.</param>
    /// <returns>The subsection if found, otherwise null.</returns>
    Task<Subsection?> GetByGeometryAsync(string geometry, IDbTransaction dbTransaction);

    /// <summary>
    /// Count subsections by garden plot ID.
    /// </summary>
    /// <param name="gardenPlotId">The garden plot ID to count for.</param>
    /// <param name="dbTransaction">The database transaction to use.</param>
    /// <returns>The count of subsections for the given garden plot.</returns>
    Task<int> CountByGardenPlotIdAsync(Guid gardenPlotId, IDbTransaction dbTransaction);

    /// <summary>
    /// Create a new subsection.
    /// </summary>
    /// <param name="subsection">The subsection to create.</param>
    /// <param name="dbTransaction">The database transaction to use.</param>
    /// <returns>The created subsection with generated ID and timestamps.</returns>
    Task<Subsection> CreateAsync(Subsection subsection, IDbTransaction dbTransaction);

    /// <summary>
    /// Update an existing subsection.
    /// </summary>
    /// <param name="subsection">The updated subsection.</param>
    /// <param name="dbTransaction">The database transaction to use.</param>
    /// <returns>True if updated successfully, false otherwise.</returns>
    Task<bool> UpdateAsync(Subsection subsection, IDbTransaction dbTransaction);

    /// <summary>
    /// Delete a subsection.
    /// </summary>
    /// <param name="id">The UUID of the subsection to delete.</param>
    /// <param name="dbTransaction">The database transaction to use.</param>
    /// <returns>True if deleted successfully, otherwise false.</returns>
    Task<bool> DeleteAsync(Guid id, IDbTransaction dbTransaction);
}
