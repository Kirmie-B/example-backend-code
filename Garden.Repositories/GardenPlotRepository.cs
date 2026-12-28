using System.Data;
using Garden.Models;
using Garden.DataAccess.DataAccessObjects.Interfaces;
using Garden.Repositories.Interfaces;

namespace Garden.Repositories;

/// <summary>
/// Repository implementation for garden plots.
/// </summary>
public class GardenPlotRepository : IGardenPlotRepository
{
    private readonly IGardenPlotDao _gardenPlotDao;

    /// <summary>
    /// Constructor.
    /// </summary>
    /// <param name="gardenPlotDao">The garden plot DAO.</param>
    public GardenPlotRepository(IGardenPlotDao gardenPlotDao)
    {
        _gardenPlotDao = gardenPlotDao;
    }

    /// <inheritdoc/>
    public async Task<List<GardenPlot>> GetAllAsync(IDbTransaction dbTransaction)
    {
        return await _gardenPlotDao.GetAllAsync(dbTransaction);
    }

    /// <inheritdoc/>
    public async Task<GardenPlot?> GetByIdAsync(Guid id, IDbTransaction dbTransaction)
    {
        return await _gardenPlotDao.GetByIdAsync(id, dbTransaction);
    }

    /// <inheritdoc/>
    public async Task<GardenPlot?> GetByLatLonApproximatelyAsync(decimal latitude, decimal longitude, IDbTransaction dbTransaction)
    {
        return await _gardenPlotDao.GetByLatLonApproximatelyAsync(latitude, longitude, dbTransaction);
    }

    /// <inheritdoc/>
    public async Task<GardenPlot> CreateAsync(GardenPlot gardenPlot, IDbTransaction dbTransaction)
    {
        return await _gardenPlotDao.CreateAsync(gardenPlot, dbTransaction);
    }

    /// <inheritdoc/>
    public async Task<bool> UpdateAsync(GardenPlot gardenPlot, IDbTransaction dbTransaction)
    {
        return await _gardenPlotDao.UpdateAsync(gardenPlot, dbTransaction);
    }

    /// <inheritdoc/>
    public async Task<bool> DeleteAsync(Guid id, IDbTransaction dbTransaction)
    {
        return await _gardenPlotDao.DeleteAsync(id, dbTransaction);
    }
}
