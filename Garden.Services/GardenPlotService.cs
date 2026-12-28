using Garden.DataAccess;
using Garden.Models;
using Garden.Repositories.Interfaces;
using Garden.Services.Interfaces;

namespace Garden.Services;

/// <summary>
/// Service implementation for garden plot business operations.
/// </summary>
public class GardenPlotService : IGardenPlotService
{
    private readonly IGardenPlotRepository _gardenPlotRepository;
    private readonly ISubsectionRepository _subsectionRepository;
    private readonly IDapperDbContext _dbContext;

    /// <summary>
    /// Only constructor.
    /// </summary>
    public GardenPlotService(
        IGardenPlotRepository gardenPlotRepository,
        ISubsectionRepository subsectionRepository,
        IDapperDbContext dbContext)
    {
        _gardenPlotRepository = gardenPlotRepository;
        _subsectionRepository = subsectionRepository;
        _dbContext = dbContext;
    }

    /// <inheritdoc/>
    public async Task<List<GardenPlot>> GetAllAsync()
    {
        using var dbTransaction = _dbContext.DbConnection.BeginTransaction();

        return await _gardenPlotRepository.GetAllAsync(dbTransaction);
    }

    /// <inheritdoc/>
    public async Task<GardenPlot?> GetByIdAsync(Guid id)
    {
        using var dbTransaction = _dbContext.DbConnection.BeginTransaction();

        return await _gardenPlotRepository.GetByIdAsync(id, dbTransaction);
    }

    /// <inheritdoc/>
    public async Task<GardenPlot?> GetByLatLonApproximatelyAsync(decimal latitude, decimal longitude)
    {
        using var dbTransaction = _dbContext.DbConnection.BeginTransaction();

        return await _gardenPlotRepository.GetByLatLonApproximatelyAsync(latitude, longitude, dbTransaction);
    }

    /// <inheritdoc/>
    public async Task<GardenPlot> CreateAsync(GardenPlot gardenPlot)
    {
        using var dbTransaction = _dbContext.DbConnection.BeginTransaction();
        var createdGardenPlot = await _gardenPlotRepository.CreateAsync(gardenPlot, dbTransaction);
        dbTransaction.Commit();

        return createdGardenPlot;
    }

    /// <inheritdoc/>
    public async Task<GardenPlot?> UpdateAsync(GardenPlot gardenPlot)
    {
        using var dbTransaction = _dbContext.DbConnection.BeginTransaction();
        var isUpdated = await _gardenPlotRepository.UpdateAsync(gardenPlot, dbTransaction);

        if (!isUpdated)
            return null;

        var updatedGardenPlot = await _gardenPlotRepository.GetByIdAsync(gardenPlot.Id, dbTransaction);
        dbTransaction.Commit();

        return updatedGardenPlot;
    }

    /// <inheritdoc/>
    public async Task<bool> DeleteAsync(Guid id)
    {
        using var dbTransaction = _dbContext.DbConnection.BeginTransaction();
        var isDeleted = await _gardenPlotRepository.DeleteAsync(id, dbTransaction);
        dbTransaction.Commit();

        return isDeleted;
    }
}
