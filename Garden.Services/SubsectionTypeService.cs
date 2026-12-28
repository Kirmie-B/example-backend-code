using Garden.DataAccess;
using Garden.Models;
using Garden.Repositories.Interfaces;
using Garden.Services.Interfaces;

namespace Garden.Services;

/// <summary>
/// Service implementation for subsection type business operations.
/// </summary>
public class SubsectionTypeService : ISubsectionTypeService
{
    private readonly IGardenPlotRepository _gardenPlotRepository;
    private readonly ISubsectionTypeRepository _subsectionTypeRepository;
    private readonly IDapperDbContext _dbContext;

    /// <summary>
    /// Only constructor.
    /// </summary>
    public SubsectionTypeService(
        IGardenPlotRepository gardenPlotRepository,
        ISubsectionTypeRepository subsectionTypeRepository,
        IDapperDbContext dbContext)
    {
        _gardenPlotRepository = gardenPlotRepository;
        _subsectionTypeRepository = subsectionTypeRepository;
        _dbContext = dbContext;
    }

    /// <inheritdoc/>
    public async Task<List<SubsectionType>> GetAllAsync()
    {
        using var dbTransaction = _dbContext.DbConnection.BeginTransaction();

        return await _subsectionTypeRepository.GetAllAsync(dbTransaction);
    }

    /// <inheritdoc/>
    public async Task<SubsectionType?> GetByIdAsync(int id)
    {
        using var dbTransaction = _dbContext.DbConnection.BeginTransaction();

        return await _subsectionTypeRepository.GetByIdAsync(id, dbTransaction);
    }

    /// <inheritdoc/>
    public async Task<SubsectionType> CreateAsync(SubsectionType subsectionType)
    {
        using var dbTransaction = _dbContext.DbConnection.BeginTransaction();
        var createdSubsectionType = await _subsectionTypeRepository.CreateAsync(subsectionType, dbTransaction);
        dbTransaction.Commit();

        return createdSubsectionType;
    }

    /// <inheritdoc/>
    public async Task<SubsectionType?> UpdateAsync(SubsectionType subsectionType)
    {
        using var dbTransaction = _dbContext.DbConnection.BeginTransaction();
        var isUpdated = await _subsectionTypeRepository.UpdateAsync(subsectionType, dbTransaction);

        if (!isUpdated)
            return null;

        var updatedSubsectionType = await _subsectionTypeRepository.GetByIdAsync(subsectionType.Id, dbTransaction);
        dbTransaction.Commit();

        return updatedSubsectionType;
    }

    /// <inheritdoc/>
    public async Task<bool> DeleteAsync(int id)
    {
        using var dbTransaction = _dbContext.DbConnection.BeginTransaction();
        var isDeleted = await _subsectionTypeRepository.DeleteAsync(id, dbTransaction);
        dbTransaction.Commit();

        return isDeleted;
    }
}
