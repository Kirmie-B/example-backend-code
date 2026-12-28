using Garden.Models;

namespace Garden.Services.Interfaces;

/// <summary>
/// Service interface for garden plot business operations.
/// </summary>
public interface IGardenPlotService
{
    /// <summary>
    /// Get all garden plots.
    /// </summary>
    /// <returns>A list of all garden plots.</returns>
    Task<List<GardenPlot>> GetAllAsync();

    /// <summary>
    /// Get a garden plot by ID.
    /// </summary>
    /// <param name="id">The UUID of the garden plot to look for.</param>
    /// <returns>The garden plot or null if not found.</returns>
    Task<GardenPlot?> GetByIdAsync(Guid id);

    /// <summary>
    /// Get a garden plot by approximate GPS coordinates.
    /// </summary>
    /// <param name="latitude">The latitude to search by.</param>
    /// <param name="longitude">The longitude to search by.</param>
    /// <returns>The garden plot if one is found near the coordinates, otherwise null.</returns>
    Task<GardenPlot?> GetByLatLonApproximatelyAsync(decimal latitude, decimal longitude);

    /// <summary>
    /// Create a new garden plot.
    /// </summary>
    /// <param name="gardenPlot">The garden plot to create.</param>
    /// <returns>The created garden plot including its timestamps.</returns>
    Task<GardenPlot> CreateAsync(GardenPlot gardenPlot);

    /// <summary>
    /// Update an existing garden plot.
    /// </summary>
    /// <param name="gardenPlot">The garden plot containing the updated data.</param>
    /// <returns>The updated garden plot or null if it does not exist.</returns>
    Task<GardenPlot?> UpdateAsync(GardenPlot gardenPlot);

    /// <summary>
    /// Delete a garden plot.
    /// </summary>
    /// <param name="id">The UUID of the garden plot to delete.</param>
    /// <returns>True if deleted successfully, false otherwise.</returns>
    Task<bool> DeleteAsync(Guid id);
}
