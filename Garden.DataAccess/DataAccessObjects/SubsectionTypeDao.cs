using Garden.DataAccess.DataAccessObjects.Interfaces;
using Garden.Models;
using System.Data;
using Dapper;

namespace Garden.DataAccess.DataAccessObjects;

/// <summary>
/// Data access object (DAO) for database calls related to the subsection_type table.
/// </summary>
public class SubsectionTypeDao : ISubsectionTypeDao
{
    private readonly IDapperWrapper _dapperWrapper;

    /// <summary>
    /// Only constructor.
    /// </summary>
    public SubsectionTypeDao(IDapperWrapper dapperWrapper)
    {
        _dapperWrapper = dapperWrapper;
    }

    /// <summary>
    /// Get all subsection types from the database.
    /// </summary>
    /// <param name="dbTransaction">The database transaction to use for this call.</param>
    /// <returns>A list containing all of the subsection types.</returns>
    public async Task<List<SubsectionType>> GetAllAsync(IDbTransaction dbTransaction)
    {
        var sqlQuery = $@"
            SELECT 
                id AS {nameof(SubsectionType.Id)},
                name AS {nameof(SubsectionType.Name)},
                description AS {nameof(SubsectionType.Description)},
                created_at AS {nameof(SubsectionType.Created)},
                updated_at AS {nameof(SubsectionType.Updated)}
            FROM subsection_type";

        var subsectionTypes = await _dapperWrapper.QueryAsync<SubsectionType>(dbTransaction.Connection!, sqlQuery);
        return subsectionTypes.ToList();
    }

    /// <summary>
    /// Get a subsection type by its ID.
    /// </summary>
    /// <param name="id">The ID of the subsection type to retrieve.</param>
    /// <param name="dbTransaction">The database transaction to use for this call.</param>
    /// <returns>The subsection type if found, otherwise null.</returns>
    public async Task<SubsectionType?> GetByIdAsync(int id, IDbTransaction dbTransaction)
    {
        var sqlQuery = $@"
            SELECT 
                id AS {nameof(SubsectionType.Id)},
                name AS {nameof(SubsectionType.Name)},
                description AS {nameof(SubsectionType.Description)},
                created_at AS {nameof(SubsectionType.Created)},
                updated_at AS {nameof(SubsectionType.Updated)}
            FROM subsection_type
            WHERE id = @Id";

        var result = await _dapperWrapper.QueryFirstOrDefaultAsync<SubsectionType>(dbTransaction.Connection!, sqlQuery, new { Id = id });
        return result;
    }

    /// <summary>
    /// Create a new subsection type in the database.
    /// </summary>
    /// <param name="subsectionType">The subsection type to create.</param>
    /// <param name="dbTransaction">The database transaction to use for this call.</param>
    /// <returns>The newly created subsection type with auto-generated ID and timestamps.</returns>
    public async Task<SubsectionType> CreateAsync(SubsectionType subsectionType, IDbTransaction dbTransaction)
    {
        var sqlQuery = $@"
            INSERT INTO subsection_type (id, name, description, created_at, updated_at) 
            VALUES (@Id, @Name, @Description, NOW(), NOW()) RETURNING *";

        subsectionType = await _dapperWrapper.QueryFirstOrDefaultAsync<SubsectionType>(dbTransaction.Connection!, sqlQuery, new { Id = subsectionType.Id, Name = subsectionType.Name, Description = subsectionType.Description });
        return subsectionType;
    }

    /// <summary>
    /// Update an existing subsection type in the database.
    /// </summary>
    /// <param name="subsectionType">The subsection type to update.</param>
    /// <param name="dbTransaction">The database transaction to use for this call.</param>
    /// <returns>True if updated successfully, otherwise false.</returns>
    public async Task<bool> UpdateAsync(SubsectionType subsectionType, IDbTransaction dbTransaction)
    {
        var sqlQuery = $@"
            UPDATE subsection_type 
            SET name = @Name, description = @Description, updated_at = NOW()
            WHERE id = @Id";

        var result = await _dapperWrapper.ExecuteAwaitAsync(dbTransaction.Connection!, sqlQuery, new { Id = subsectionType.Id, Name = subsectionType.Name, Description = subsectionType.Description });
        return result > 0;
    }

    /// <summary>
    /// Delete a subsection type from the database.
    /// </summary>
    /// <param name="id">The ID of the subsection type to delete.</param>
    /// <param name="dbTransaction">The database transaction to use for this call.</param>
    /// <returns>True if deleted successfully, otherwise false.</returns>
    public async Task<bool> DeleteAsync(int id, IDbTransaction dbTransaction)
    {
        var sqlQuery = $@"
            DELETE FROM subsection_type 
            WHERE id = @Id";

        var result = await _dapperWrapper.ExecuteAwaitAsync(dbTransaction.Connection!, sqlQuery, new { Id = id });
        return result > 0;
    }
}
