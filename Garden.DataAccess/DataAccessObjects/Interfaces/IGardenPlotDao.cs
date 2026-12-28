using Garden.Models;
using System.Data;

namespace Garden.DataAccess.DataAccessObjects.Interfaces;

/// <summary>
/// Interface for the <see cref="GardenPlotDao"/> class.
/// </summary>
public interface IGardenPlotDao
{
    /// <summary>
    /// Get all garden plots from the database.
    /// </summary>
    /// <param name="dbTransaction">The database transaction to use for this call.</param>
    /// <returns>A list containing all of the garden plots.</returns>
    Task<List<GardenPlot>> GetAllAsync(IDbTransaction dbTransaction);

    /// <summary>
    /// Get a garden plot by its ID (UUID).
    /// </summary>
    /// <param name="id">The UUID of the garden plot to retrieve.</param>
    /// <param name="dbTransaction">The database transaction to use for this call.</param>
    /// <returns>The garden plot if found, otherwise null.</returns>
    Task<GardenPlot?> GetByIdAsync(Guid id, IDbTransaction dbTransaction);

    /// <summary>
    /// Get a garden plot by its approximate lat/lon (fuzzy match).
    /// </summary>
    /// <param name="latitude">The latitude to search for.</param>
    /// <param name="longitude">The longitude to search for.</param>
    /// <param name="dbTransaction">The database transaction to use for this call.</param>
    /// <returns>The garden plot if found, otherwise null.</returns>
    Task<GardenPlot?> GetByLatLonApproximatelyAsync(decimal latitude, decimal longitude, IDbTransaction dbTransaction);

    /// <summary>
    /// Create a new garden plot in the database.
    /// </summary>
    /// <param name="gardenPlot">The garden plot to create.</param>
    /// <param name="dbTransaction">The database transaction to use for this call.</param>
    /// <returns>The newly created garden plot with auto-generated ID and timestamps.</returns>
    Task<GardenPlot> CreateAsync(GardenPlot gardenPlot, IDbTransaction dbTransaction);

    /// <summary>
    /// Update an existing garden plot in the database.
    /// </summary>
    /// <param name="gardenPlot">The garden plot to update.</param>
    /// <param name="dbTransaction">The database transaction to use for this call.</param>
    /// <returns>True if updated successfully, otherwise false.</returns>
    Task<bool> UpdateAsync(GardenPlot gardenPlot, IDbTransaction dbTransaction);

    /// <summary>
    /// Delete a garden plot from the database.
    /// </summary>
    /// <param name="id">The UUID of the garden plot to delete.</param>
    /// <param name="dbTransaction">The database transaction to use for this call.</param>
    /// <returns>True if deleted successfully, otherwise false.</returns>
    Task<bool> DeleteAsync(Guid id, IDbTransaction dbTransaction);
}
