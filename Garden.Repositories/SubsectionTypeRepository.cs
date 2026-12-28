using System.Data;
using Garden.Models;
using Garden.DataAccess.DataAccessObjects.Interfaces;
using Garden.Repositories.Interfaces;

namespace Garden.Repositories;

/// <summary>
/// Repository implementation for subsection types.
/// </summary>
public class SubsectionTypeRepository : ISubsectionTypeRepository
{
    private readonly ISubsectionTypeDao _subsectionTypeDao;

    /// <summary>
    /// Constructor.
    /// </summary>
    /// <param name="subsectionTypeDao">The subsection type DAO.</param>
    public SubsectionTypeRepository(ISubsectionTypeDao subsectionTypeDao)
    {
        _subsectionTypeDao = subsectionTypeDao;
    }

    /// <inheritdoc/>
    public async Task<List<SubsectionType>> GetAllAsync(IDbTransaction dbTransaction)
    {
        return await _subsectionTypeDao.GetAllAsync(dbTransaction);
    }

    /// <inheritdoc/>
    public async Task<SubsectionType?> GetByIdAsync(int id, IDbTransaction dbTransaction)
    {
        return await _subsectionTypeDao.GetByIdAsync(id, dbTransaction);
    }

    /// <inheritdoc/>
    public async Task<SubsectionType> CreateAsync(SubsectionType subsectionType, IDbTransaction dbTransaction)
    {
        return await _subsectionTypeDao.CreateAsync(subsectionType, dbTransaction);
    }

    /// <inheritdoc/>
    public async Task<bool> UpdateAsync(SubsectionType subsectionType, IDbTransaction dbTransaction)
    {
        return await _subsectionTypeDao.UpdateAsync(subsectionType, dbTransaction);
    }

    /// <inheritdoc/>
    public async Task<bool> DeleteAsync(int id, IDbTransaction dbTransaction)
    {
        return await _subsectionTypeDao.DeleteAsync(id, dbTransaction);
    }
}
