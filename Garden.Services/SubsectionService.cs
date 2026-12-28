using Garden.DataAccess;
using Garden.Models;
using Garden.Repositories.Interfaces;
using Garden.Services.Interfaces;

namespace Garden.Services;

/// <summary>
/// Service implementation for subsection business operations.
/// </summary>
public class SubsectionService : ISubsectionService
{
    private readonly IGardenPlotRepository _gardenPlotRepository;
    private readonly ISubsectionTypeRepository _subsectionTypeRepository;
    private readonly ISubsectionRepository _subsectionRepository;
    private readonly IDapperDbContext _dbContext;

    /// <summary>
    /// Only constructor.
    /// </summary>
    public SubsectionService(
        IGardenPlotRepository gardenPlotRepository,
        ISubsectionTypeRepository subsectionTypeRepository,
        ISubsectionRepository subsectionRepository,
        IDapperDbContext dbContext)
    {
        _gardenPlotRepository = gardenPlotRepository;
        _subsectionTypeRepository = subsectionTypeRepository;
        _subsectionRepository = subsectionRepository;
        _dbContext = dbContext;
    }

    /// <inheritdoc/>
    public async Task<List<Subsection>> GetAllAsync()
    {
        using var dbTransaction = _dbContext.DbConnection.BeginTransaction();

        return await _subsectionRepository.GetAllAsync(dbTransaction);
    }

    /// <inheritdoc/>
    public async Task<Subsection?> GetByIdAsync(Guid id)
    {
        using var dbTransaction = _dbContext.DbConnection.BeginTransaction();

        return await _subsectionRepository.GetByIdAsync(id, dbTransaction);
    }

    /// <inheritdoc/>
    public async Task<List<Subsection>> GetByIdGardenPlotTypeAsync(Guid gardenPlotId, int subsectionTypeId)
    {
        using var dbTransaction = _dbContext.DbConnection.BeginTransaction();

        return await _subsectionRepository.GetByIdGardenPlotTypeAsync(gardenPlotId, subsectionTypeId, dbTransaction);
    }

    /// <inheritdoc/>
    public async Task<Subsection?> GetByGeometryAsync(string geometry)
    {
        using var dbTransaction = _dbContext.DbConnection.BeginTransaction();

        return await _subsectionRepository.GetByGeometryAsync(geometry, dbTransaction);
    }

    /// <inheritdoc/>
    public async Task<int> CountByGardenPlotIdAsync(Guid gardenPlotId)
    {
        using var dbTransaction = _dbContext.DbConnection.BeginTransaction();

        return await _subsectionRepository.CountByGardenPlotIdAsync(gardenPlotId, dbTransaction);
    }

    /// <inheritdoc/>
    public async Task<Subsection> CreateAsync(Subsection subsection)
    {
        using var dbTransaction = _dbContext.DbConnection.BeginTransaction();
        var createdSubsection = await _subsectionRepository.CreateAsync(subsection, dbTransaction);
        dbTransaction.Commit();

        return createdSubsection;
    }

    /// <inheritdoc/>
    public async Task<Subsection?> UpdateAsync(Subsection subsection)
    {
        using var dbTransaction = _dbContext.DbConnection.BeginTransaction();
        var isUpdated = await _subsectionRepository.UpdateAsync(subsection, dbTransaction);

        if (!isUpdated)
            return null;

        var updatedSubsection = await _subsectionRepository.GetByIdAsync(subsection.Id, dbTransaction);
        dbTransaction.Commit();

        return updatedSubsection;
    }

    /// <inheritdoc/>
    public async Task<bool> DeleteAsync(Guid id)
    {
        using var dbTransaction = _dbContext.DbConnection.BeginTransaction();
        var isDeleted = await _subsectionRepository.DeleteAsync(id, dbTransaction);
        dbTransaction.Commit();

        return isDeleted;
    }
}
