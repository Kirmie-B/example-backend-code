using System.Data;
using Garden.Models;
using Garden.DataAccess.DataAccessObjects.Interfaces;
using Garden.Repositories.Interfaces;

namespace Garden.Repositories;

/// <summary>
/// Repository implementation for subsections.
/// </summary>
public class SubsectionRepository : ISubsectionRepository
{
    private readonly ISubsectionDao _subsectionDao;

    /// <summary>
    /// Constructor.
    /// </summary>
    /// <param name="subsectionDao">The subsection DAO.</param>
    public SubsectionRepository(ISubsectionDao subsectionDao)
    {
        _subsectionDao = subsectionDao;
    }

    /// <inheritdoc/>
    public async Task<List<Subsection>> GetAllAsync(IDbTransaction dbTransaction)
    {
        return await _subsectionDao.GetAllAsync(dbTransaction);
    }

    /// <inheritdoc/>
    public async Task<Subsection?> GetByIdAsync(Guid id, IDbTransaction dbTransaction)
    {
        return await _subsectionDao.GetByIdAsync(id, dbTransaction);
    }

    /// <inheritdoc/>
    public async Task<List<Subsection>> GetByGardenPlotIdAndSubsectionTypeIdAsync(Guid gardenPlotId, int subsectionTypeId, IDbTransaction dbTransaction)
    {
        var subsection = await _subsectionDao.GetByGardenPlotIdAndSubsectionTypeIdAsync(gardenPlotId, subsectionTypeId, dbTransaction);
        return subsection != null ? new List<Subsection> { subsection } : [];
    }

    /// <inheritdoc/>
    public async Task<Subsection?> GetByGeometryAsync(string geometry, IDbTransaction dbTransaction)
    {
        return await _subsectionDao.GetByGeometryAsync(geometry, dbTransaction);
    }

    /// <inheritdoc/>
    public async Task<int> CountByGardenPlotIdAsync(Guid gardenPlotId, IDbTransaction dbTransaction)
    {
        return await _subsectionDao.CountByGardenPlotIdAsync(gardenPlotId, dbTransaction);
    }

    /// <inheritdoc/>
    public async Task<Subsection> CreateAsync(Subsection subsection, IDbTransaction dbTransaction)
    {
        return await _subsectionDao.CreateAsync(subsection, dbTransaction);
    }

    /// <inheritdoc/>
    public async Task<bool> UpdateAsync(Subsection subsection, IDbTransaction dbTransaction)
    {
        return await _subsectionDao.UpdateAsync(subsection, dbTransaction);
    }

    /// <inheritdoc/>
    public async Task<bool> DeleteAsync(Guid id, IDbTransaction dbTransaction)
    {
        return await _subsectionDao.DeleteAsync(id, dbTransaction);
    }
}
