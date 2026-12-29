using Garden.DataAccess.DataAccessObjects.Interfaces;
using Garden.Models;
using System.Data;
using Dapper;

namespace Garden.DataAccess.DataAccessObjects;

/// <summary>
/// Data access object (DAO) for database calls related to the garden_plot table.
/// </summary>
public class GardenPlotDao : IGardenPlotDao
{
    private readonly IDapperWrapper _dapperWrapper;

    /// <summary>
    /// Only constructor.
    /// </summary>
    public GardenPlotDao(IDapperWrapper dapperWrapper)
    {
        _dapperWrapper = dapperWrapper;
    }

    /// <summary>
    /// Get all garden plots from the database.
    /// </summary>
    /// <param name="dbTransaction">The database transaction to use for this call.</param>
    /// <returns>A list containing all of the garden plots.</returns>
    public async Task<List<GardenPlot>> GetAllAsync(IDbTransaction dbTransaction)
    {
        var sqlQuery = $@"
            SELECT 
                id AS {nameof(GardenPlot.Id)},
                name AS {nameof(GardenPlot.Name)},
                total_area_square_foot AS {nameof(GardenPlot.TotalAreaSquareFoot)},
                true_north_degrees AS {nameof(GardenPlot.TrueNorthDegrees)},
                latitude AS {nameof(GardenPlot.Latitude)},
                longitude AS {nameof(GardenPlot.Longitude)},
                notes AS {nameof(GardenPlot.Notes)},
                description AS {nameof(GardenPlot.Description)},
                created AS {nameof(GardenPlot.Created)},
                updated AS {nameof(GardenPlot.Updated)}
            FROM garden_plot";

        var gardenPlots = await _dapperWrapper.QueryAsync<GardenPlot>(dbTransaction.Connection!, sqlQuery);
        return gardenPlots.ToList();
    }

    /// <summary>
    /// Get a garden plot by its ID (UUID).
    /// </summary>
    /// <param name="id">The UUID of the garden plot to retrieve.</param>
    /// <param name="dbTransaction">The database transaction to use for this call.</param>
    /// <returns>The garden plot if found, otherwise null.</returns>
    public async Task<GardenPlot?> GetByIdAsync(Guid id, IDbTransaction dbTransaction)
    {
        var sqlQuery = $@"
            SELECT 
                id AS {nameof(GardenPlot.Id)},
                name AS {nameof(GardenPlot.Name)},
                total_area_square_foot AS {nameof(GardenPlot.TotalAreaSquareFoot)},
                true_north_degrees AS {nameof(GardenPlot.TrueNorthDegrees)},
                latitude AS {nameof(GardenPlot.Latitude)},
                longitude AS {nameof(GardenPlot.Longitude)},
                notes AS {nameof(GardenPlot.Notes)},
                description AS {nameof(GardenPlot.Description)},
                created AS {nameof(GardenPlot.Created)},
                updated AS {nameof(GardenPlot.Updated)}
            FROM garden_plot
            WHERE id = @Id";

        var parameters = new { Id = id };
        var gardenPlot = await _dapperWrapper.QueryFirstOrDefaultAsync<GardenPlot>(dbTransaction.Connection!, sqlQuery, parameters);
        return gardenPlot;
    }

    /// <summary>
    /// Get a garden plot by its approximate lat/lon (fuzzy match).
    /// </summary>
    /// <param name="latitude">The latitude to search for.</param>
    /// <param name="longitude">The longitude to search for.</param>
    /// <param name="dbTransaction">The database transaction to use for this call.</param>
    /// <returns>The garden plot if found, otherwise null.</returns>
    public async Task<GardenPlot?> GetByLatLonApproximatelyAsync(decimal latitude, decimal longitude, IDbTransaction dbTransaction)
    {
        var sqlQuery = $@"
            SELECT 
                id AS {nameof(GardenPlot.Id)},
                name AS {nameof(GardenPlot.Name)},
                total_area_square_foot AS {nameof(GardenPlot.TotalAreaSquareFoot)},
                true_north_degrees AS {nameof(GardenPlot.TrueNorthDegrees)},
                latitude AS {nameof(GardenPlot.Latitude)},
                longitude AS {nameof(GardenPlot.Longitude)},
                notes AS {nameof(GardenPlot.Notes)},
                description AS {nameof(GardenPlot.Description)},
                created AS {nameof(GardenPlot.Created)},
                updated AS {nameof(GardenPlot.Updated)}
            FROM garden_plot
            WHERE latitude IS NOT NULL 
            AND longitude IS NOT NULL 
            AND abs(latitude - @Latitude) < 0.1 
            AND abs(longitude - @Longitude) < 0.1";

        var parameters = new { Latitude = latitude, Longitude = longitude };
        var gardenPlot = await _dapperWrapper.QueryFirstOrDefaultAsync<GardenPlot>(dbTransaction.Connection!, sqlQuery, parameters);
        return gardenPlot;
    }

    /// <summary>
    /// Create a new garden plot in the database.
    /// </summary>
    /// <param name="gardenPlot">The garden plot to create.</param>
    /// <param name="dbTransaction">The database transaction to use for this call.</param>
    /// <returns>The newly created garden plot including the ID and timestamps generated by the database.</returns>
    public async Task<GardenPlot> CreateAsync(GardenPlot gardenPlot, IDbTransaction dbTransaction)
    {
        var sqlQuery = $@"
            INSERT INTO garden_plot (name, total_area_square_foot, true_north_degrees, latitude, longitude, notes, description) 
            VALUES (@Name, @TotalAreaSquareFoot, @TrueNorthDegrees, @Latitude, @Longitude, @Notes, @Description)
            RETURNING
                id AS {nameof(GardenPlot.Id)},
                name AS {nameof(GardenPlot.Name)},
                total_area_square_foot AS {nameof(GardenPlot.TotalAreaSquareFoot)},
                true_north_degrees AS {nameof(GardenPlot.TrueNorthDegrees)},
                latitude AS {nameof(GardenPlot.Latitude)},
                longitude AS {nameof(GardenPlot.Longitude)},
                notes AS {nameof(GardenPlot.Notes)},
                description AS {nameof(GardenPlot.Description)},
                created AS {nameof(GardenPlot.Created)},
                updated AS {nameof(GardenPlot.Updated)}";

        var parameters = new
        {
            Name = gardenPlot.Name,
            TotalAreaSquareFoot = gardenPlot.TotalAreaSquareFoot,
            TrueNorthDegrees = gardenPlot.TrueNorthDegrees,
            Latitude = gardenPlot.Latitude,
            Longitude = gardenPlot.Longitude,
            Notes = gardenPlot.Notes,
            Description = gardenPlot.Description
        };
        var createdGardenPlot = await _dapperWrapper.QueryFirstOrDefaultAsync<GardenPlot>(dbTransaction.Connection!, sqlQuery, parameters);
        return createdGardenPlot;
    }

    /// <summary>
    /// Update an existing garden plot in the database.
    /// </summary>
    /// <param name="gardenPlot">The garden plot to update.</param>
    /// <param name="dbTransaction">The database transaction to use for this call.</param>
    /// <returns>True if updated successfully, otherwise false.</returns>
    public async Task<bool> UpdateAsync(GardenPlot gardenPlot, IDbTransaction dbTransaction)
    {
        var sqlQuery = $@"
            UPDATE garden_plot 
            SET name = @Name, total_area_square_foot = @TotalAreaSquareFoot, true_north_degrees = @TrueNorthDegrees,
                latitude = @Latitude, longitude = @Longitude, notes = @Notes, description = @Description, updated = NOW()
            WHERE id = @Id";

        var parameters = new
        {
            Id = gardenPlot.Id,
            Name = gardenPlot.Name,
            TotalAreaSquareFoot = gardenPlot.TotalAreaSquareFoot,
            TrueNorthDegrees = gardenPlot.TrueNorthDegrees,
            Latitude = gardenPlot.Latitude,
            Longitude = gardenPlot.Longitude,
            Notes = gardenPlot.Notes,
            Description = gardenPlot.Description
        };
        var affectedRowCount = await _dapperWrapper.ExecuteAsync(dbTransaction.Connection!, sqlQuery, parameters);
        return affectedRowCount > 0;
    }

    /// <summary>
    /// Delete a garden plot from the database.
    /// </summary>
    /// <param name="id">The UUID of the garden plot to delete.</param>
    /// <param name="dbTransaction">The database transaction to use for this call.</param>
    /// <returns>True if deleted successfully, otherwise false.</returns>
    public async Task<bool> DeleteAsync(Guid id, IDbTransaction dbTransaction)
    {
        var sqlQuery = $@"
            DELETE FROM garden_plot 
            WHERE id = @Id";

        var parameters = new { Id = id };
        var affectedRowCount = await _dapperWrapper.ExecuteAsync(dbTransaction.Connection!, sqlQuery, parameters);
        return affectedRowCount > 0;
    }
}
