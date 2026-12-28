using Garden.Models;
using System.Data;

namespace Garden.DataAccess.DataAccessObjects.Interfaces;

/// <summary>
/// Interface for the <see cref="SubsectionDao"/> class.
/// </summary>
public interface ISubsectionDao
{
    /// <summary>
    /// Get all subsections from the database.
    /// </summary>
    /// <param name="dbTransaction">The database transaction to use for this call.</param>
    /// <returns>A list containing all of the subsections.</returns>
    Task<List<Subsection>> GetAllAsync(IDbTransaction dbTransaction);

    /// <summary>
    /// Get a subsection by its ID (UUID).
    /// </summary>
    /// <param name="id">The UUID of the subsection to retrieve.</param>
    /// <param name="dbTransaction">The database transaction to use for this call.</param>
    /// <returns>The subsection if found, otherwise null.</returns>
    Task<Subsection?> GetByIdAsync(Guid id, IDbTransaction dbTransaction);

    /// <summary>
    /// Get a subsection by its garden plot ID and area type ID.
    /// </summary>
    /// <param name="gardenPlotId">The ID of the garden plot.</param>
    /// <param name="subsectionTypeId">The ID of the subsection type.</param>
    /// <param name="dbTransaction">The database transaction to use for this call.</param>
    /// <returns>The subsection if found, otherwise null.</returns>
    Task<Subsection?> GetByIdGardenPlotTypeAsync(Guid gardenPlotId, int subsectionTypeId, IDbTransaction dbTransaction);

    /// <summary>
    /// Get a subsection by its WKT geometry string.
    /// </summary>
    /// <param name="geometry">The WKT geometry to search for.</param>
    /// <param name="dbTransaction">The database transaction to use for this call.</param>
    /// <returns>The subsection if found, otherwise null.</returns>
    Task<Subsection?> GetByGeometryAsync(string geometry, IDbTransaction dbTransaction);

    /// <summary>
    /// Count the number of subsections in a specific garden plot.
    /// </summary>
    /// <param name="gardenPlotId">The ID of the garden plot to count.</param>
    /// <param name="dbTransaction">The database transaction to use for this call.</param>
    /// <returns>The count of subsections for that garden plot.</returns>
    Task<int> CountByGardenPlotIdAsync(Guid gardenPlotId, IDbTransaction dbTransaction);

    /// <summary>
    /// Create a new subsection in the database.
    /// </summary>
    /// <param name="subsection">The subsection to create.</param>
    /// <param name="dbTransaction">The database transaction to use for this call.</param>
    /// <returns>The newly created subsection with auto-generated ID and timestamps.</returns>
    Task<Subsection> CreateAsync(Subsection subsection, IDbTransaction dbTransaction);

    /// <summary>
    /// Update an existing subsection in the database.
    /// </summary>
    /// <param name="subsection">The subsection to update.</param>
    /// <param name="dbTransaction">The database transaction to use for this call.</param>
    /// <returns>True if updated successfully, otherwise false.</returns>
    Task<bool> UpdateAsync(Subsection subsection, IDbTransaction dbTransaction);

    /// <summary>
    /// Delete a subsection from the database.
    /// </summary>
    /// <param name="id">The UUID of the subsection to delete.</param>
    /// <param name="dbTransaction">The database transaction to use for this call.</param>
    /// <returns>True if deleted successfully, otherwise false.</returns>
    Task<bool> DeleteAsync(Guid id, IDbTransaction dbTransaction);
}
