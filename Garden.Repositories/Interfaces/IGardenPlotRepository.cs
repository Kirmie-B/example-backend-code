using System.Data;
using Garden.Models;

namespace Garden.Repositories.Interfaces;

/// <summary>
/// Repository interface for garden plot data access.
/// </summary>
public interface IGardenPlotRepository
{
    /// <summary>
    /// Get all garden plots.
    /// </summary>
    /// <param name="dbTransaction">The database transaction to use.</param>
    /// <returns>A list of all garden plots.</returns>
    Task<List<GardenPlot>> GetAllAsync(IDbTransaction dbTransaction);

    /// <summary>
    /// Get a garden plot by ID.
    /// </summary>
    /// <param name="id">The UUID of the garden plot to retrieve.</param>
    /// <param name="dbTransaction">The database transaction to use.</param>
    /// <returns>The garden plot or null if not found.</returns>
    Task<GardenPlot?> GetByIdAsync(Guid id, IDbTransaction dbTransaction);

    /// <summary>
    /// Get a garden plot by approximate GPS coordinates.
    /// </summary>
    /// <param name="latitude">The latitude to search by.</param>
    /// <param name="longitude">The longitude to search by.</param>
    /// <param name="dbTransaction">The database transaction to use.</param>
    /// <returns>The garden plot if found within distance, otherwise null.</returns>
    Task<GardenPlot?> GetByLatLonApproximatelyAsync(decimal latitude, decimal longitude, IDbTransaction dbTransaction);

    /// <summary>
    /// Create a new garden plot.
    /// </summary>
    /// <param name="gardenPlot">The garden plot to create.</param>
    /// <param name="dbTransaction">The database transaction to use.</param>
    /// <returns>The created garden plot with generated ID and timestamps.</returns>
    Task<GardenPlot> CreateAsync(GardenPlot gardenPlot, IDbTransaction dbTransaction);

    /// <summary>
    /// Update an existing garden plot.
    /// </summary>
    /// <param name="gardenPlot">The updated garden plot.</param>
    /// <param name="dbTransaction">The database transaction to use.</param>
    /// <returns>True if updated successfully, false otherwise.</returns>
    Task<bool> UpdateAsync(GardenPlot gardenPlot, IDbTransaction dbTransaction);

    /// <summary>
    /// Delete a garden plot.
    /// </summary>
    /// <param name="id">The UUID of the garden plot to delete.</param>
    /// <param name="dbTransaction">The database transaction to use.</param>
    /// <returns>True if deleted successfully, false otherwise.</returns>
    Task<bool> DeleteAsync(Guid id, IDbTransaction dbTransaction);
}
