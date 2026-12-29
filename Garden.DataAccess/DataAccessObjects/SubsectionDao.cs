using Garden.DataAccess.DataAccessObjects.Interfaces;
using Garden.Models;
using System.Data;
using Dapper;

namespace Garden.DataAccess.DataAccessObjects;

/// <summary>
/// Data access object (DAO) for database calls related to the subsection table.
/// </summary>
public class SubsectionDao : ISubsectionDao
{
    private readonly IDapperWrapper _dapperWrapper;

    /// <summary>
    /// Only constructor.
    /// </summary>
    public SubsectionDao(IDapperWrapper dapperWrapper)
    {
        _dapperWrapper = dapperWrapper;
    }

    /// <summary>
    /// Get all subsections from the database.
    /// </summary>
    /// <param name="dbTransaction">The database transaction to use for this call.</param>
    /// <returns>A list containing all of the subsections.</returns>
    public async Task<List<Subsection>> GetAllAsync(IDbTransaction dbTransaction)
    {
        var sqlQuery = $@"
            SELECT 
                id AS {nameof(Subsection.Id)},
                garden_plot_id_preferred AS {nameof(Subsection.GardenPlotIdPreferred)},
                subsection_type_id AS {nameof(Subsection.SubsectionTypeId)},
                name AS {nameof(Subsection.Name)},
                geometry AS {nameof(Subsection.Geometry)},
                area_square_foot AS {nameof(Subsection.AreaSquareFoot)},
                notes AS {nameof(Subsection.Notes)},
                description AS {nameof(Subsection.Description)},
                created AS {nameof(Subsection.Created)},
                updated AS {nameof(Subsection.Updated)}
            FROM subsection";

        var subsections = await _dapperWrapper.QueryAsync<Subsection>(dbTransaction.Connection!, sqlQuery);
        return subsections.ToList();
    }

    /// <summary>
    /// Get a subsection by its ID (UUID).
    /// </summary>
    /// <param name="id">The UUID of the subsection to retrieve.</param>
    /// <param name="dbTransaction">The database transaction to use for this call.</param>
    /// <returns>The subsection if found, otherwise null.</returns>
    public async Task<Subsection?> GetByIdAsync(Guid id, IDbTransaction dbTransaction)
    {
        var sqlQuery = $@"
            SELECT 
                id AS {nameof(Subsection.Id)},
                garden_plot_id_preferred AS {nameof(Subsection.GardenPlotIdPreferred)},
                subsection_type_id AS {nameof(Subsection.SubsectionTypeId)},
                name AS {nameof(Subsection.Name)},
                geometry AS {nameof(Subsection.Geometry)},
                area_square_foot AS {nameof(Subsection.AreaSquareFoot)},
                notes AS {nameof(Subsection.Notes)},
                description AS {nameof(Subsection.Description)},
                created AS {nameof(Subsection.Created)},
                updated AS {nameof(Subsection.Updated)}
            FROM subsection
            WHERE id = @Id";

        var parameters = new { Id = id };
        var subsection = await _dapperWrapper.QueryFirstOrDefaultAsync<Subsection>(dbTransaction.Connection!, sqlQuery, parameters);
        return subsection;
    }

    /// <summary>
    /// Get a subsection by its garden plot ID and area type ID.
    /// </summary>
    /// <param name="gardenPlotId">The ID of the garden plot.</param>
    /// <param name="subsectionTypeId">The ID of the subsection type.</param>
    /// <param name="dbTransaction">The database transaction to use for this call.</param>
    /// <returns>The subsection if found, otherwise null.</returns>
    public async Task<Subsection?> GetByGardenPlotIdAndSubsectionTypeIdAsync(Guid gardenPlotId, int subsectionTypeId, IDbTransaction dbTransaction)
    {
        var sqlQuery = $@"
            SELECT 
                id AS {nameof(Subsection.Id)},
                garden_plot_id_preferred AS {nameof(Subsection.GardenPlotIdPreferred)},
                subsection_type_id AS {nameof(Subsection.SubsectionTypeId)},
                name AS {nameof(Subsection.Name)},
                geometry AS {nameof(Subsection.Geometry)},
                area_square_foot AS {nameof(Subsection.AreaSquareFoot)},
                notes AS {nameof(Subsection.Notes)},
                description AS {nameof(Subsection.Description)},
                created AS {nameof(Subsection.Created)},
                updated AS {nameof(Subsection.Updated)}
            FROM subsection
            WHERE garden_plot_id_preferred = @GardenPlotId AND subsection_type_id = @SubsectionTypeId";

        var parameters = new { GardenPlotId = gardenPlotId, SubsectionTypeId = subsectionTypeId };
        var subsection = await _dapperWrapper.QueryFirstOrDefaultAsync<Subsection>(dbTransaction.Connection!, sqlQuery, parameters);
        return subsection;
    }

    /// <summary>
    /// Get a subsection by its WKT geometry string.
    /// </summary>
    /// <param name="geometry">The WKT geometry to search for.</param>
    /// <param name="dbTransaction">The database transaction to use for this call.</param>
    /// <returns>The subsection if found, otherwise null.</returns>
    public async Task<Subsection?> GetByGeometryAsync(string geometry, IDbTransaction dbTransaction)
    {
        var sqlQuery = $@"
            SELECT 
                id AS {nameof(Subsection.Id)},
                garden_plot_id_preferred AS {nameof(Subsection.GardenPlotIdPreferred)},
                subsection_type_id AS {nameof(Subsection.SubsectionTypeId)},
                name AS {nameof(Subsection.Name)},
                geometry AS {nameof(Subsection.Geometry)},
                area_square_foot AS {nameof(Subsection.AreaSquareFoot)},
                notes AS {nameof(Subsection.Notes)},
                description AS {nameof(Subsection.Description)},
                created AS {nameof(Subsection.Created)},
                updated AS {nameof(Subsection.Updated)}
            FROM subsection
            WHERE geometry = @Geometry";

        var parameters = new { Geometry = geometry };
        var subsection = await _dapperWrapper.QueryFirstOrDefaultAsync<Subsection>(dbTransaction.Connection!, sqlQuery, parameters);
        return subsection;
    }

    /// <summary>
    /// Count the number of subsections in a specific garden plot.
    /// </summary>
    /// <param name="gardenPlotId">The ID of the garden plot to count.</param>
    /// <param name="dbTransaction">The database transaction to use for this call.</param>
    /// <returns>The count of subsections for that garden plot.</returns>
    public async Task<int> CountByGardenPlotIdAsync(Guid gardenPlotId, IDbTransaction dbTransaction)
    {
        var sqlQuery = $@"
            SELECT COUNT(*) AS Count FROM subsection WHERE garden_plot_id_preferred = @GardenPlotId";

        var parameters = new { GardenPlotId = gardenPlotId };
        int count = await _dapperWrapper.QueryFirstOrDefaultAsync<int>(dbTransaction.Connection!, sqlQuery, parameters);
        return count;
    }

    /// <summary>
    /// Create a new subsection in the database.
    /// </summary>
    /// <param name="subsection">The subsection to create.</param>
    /// <param name="dbTransaction">The database transaction to use for this call.</param>
    /// <returns>The newly created subsection including the ID and timestamps generated by the database.</returns>
    public async Task<Subsection> CreateAsync(Subsection subsection, IDbTransaction dbTransaction)
    {
        var sqlQuery = $@"
            INSERT INTO subsection (garden_plot_id_preferred, subsection_type_id, name, geometry, area_square_foot, notes, description) 
            VALUES (@GardenPlotIdPreferred, @SubsectionTypeId, @Name, @Geometry, @AreaSquareFoot, @Notes, @Description)
            RETURNING
                id AS {nameof(Subsection.Id)},
                garden_plot_id_preferred AS {nameof(Subsection.GardenPlotIdPreferred)},
                subsection_type_id AS {nameof(Subsection.SubsectionTypeId)},
                name AS {nameof(Subsection.Name)},
                geometry AS {nameof(Subsection.Geometry)},
                area_square_foot AS {nameof(Subsection.AreaSquareFoot)},
                notes AS {nameof(Subsection.Notes)},
                description AS {nameof(Subsection.Description)},
                created AS {nameof(Subsection.Created)},
                updated AS {nameof(Subsection.Updated)}";

        var parameters = new
        {
            GardenPlotIdPreferred = subsection.GardenPlotIdPreferred,
            SubsectionTypeId = subsection.SubsectionTypeId,
            Name = subsection.Name,
            Geometry = subsection.Geometry,
            AreaSquareFoot = subsection.AreaSquareFoot,
            Notes = subsection.Notes,
            Description = subsection.Description
        };
        var createdSubsection = await _dapperWrapper.QueryFirstOrDefaultAsync<Subsection>(dbTransaction.Connection!, sqlQuery, parameters);
        return createdSubsection;
    }

    /// <summary>
    /// Update an existing subsection in the database.
    /// </summary>
    /// <param name="subsection">The subsection to update.</param>
    /// <param name="dbTransaction">The database transaction to use for this call.</param>
    /// <returns>True if updated successfully, otherwise false.</returns>
    public async Task<bool> UpdateAsync(Subsection subsection, IDbTransaction dbTransaction)
    {
        var sqlQuery = $@"
            UPDATE subsection 
            SET garden_plot_id_preferred = @GardenPlotIdPreferred, subsection_type_id = @SubsectionTypeId,
                name = @Name, geometry = @Geometry, area_square_foot = @AreaSquareFoot, notes = @Notes, description = @Description, updated = NOW()
            WHERE id = @Id";

        var parameters = new
        {
            Id = subsection.Id,
            GardenPlotIdPreferred = subsection.GardenPlotIdPreferred,
            SubsectionTypeId = subsection.SubsectionTypeId,
            Name = subsection.Name,
            Geometry = subsection.Geometry,
            AreaSquareFoot = subsection.AreaSquareFoot,
            Notes = subsection.Notes,
            Description = subsection.Description
        };
        var affectedRowCount = await _dapperWrapper.ExecuteAsync(dbTransaction.Connection!, sqlQuery, parameters);
        return affectedRowCount > 0;
    }

    /// <summary>
    /// Delete a subsection from the database.
    /// </summary>
    /// <param name="id">The UUID of the subsection to delete.</param>
    /// <param name="dbTransaction">The database transaction to use for this call.</param>
    /// <returns>True if deleted successfully, otherwise false.</returns>
    public async Task<bool> DeleteAsync(Guid id, IDbTransaction dbTransaction)
    {
        var sqlQuery = $@"
            DELETE FROM subsection 
            WHERE id = @Id";

        var parameters = new { Id = id };
        var affectedRowCount = await _dapperWrapper.ExecuteAsync(dbTransaction.Connection!, sqlQuery, parameters);
        return affectedRowCount > 0;
    }
}
