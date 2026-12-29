using System.Data;
using Microsoft.Extensions.Configuration;
using Npgsql;

namespace Garden.DataAccess;

/// <summary>
/// Class for managing the creation and opening of the database connection. A connection can only run one command at a time, so a new
/// instance is needed for each request. Npgsql pools the underlying connections, so doing this does not reconnect every time.
/// </summary>
public class DapperDbContext : IDapperDbContext, IDisposable
{
    private readonly IDbConnection _dbConnection;

    /// <summary>
    /// Only constructor. Creates and opens a new database connection using the provided configuration.
    /// </summary>
    public DapperDbContext(IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("DefaultConnection");
        _dbConnection = new NpgsqlConnection(connectionString);
        _dbConnection.Open();
    }

    /// <summary>
    /// Access to the underlying database connection.
    /// </summary>
    public IDbConnection DbConnection => _dbConnection;

    /// <summary>
    /// Closes the connection, which returns it to the pool for another request to use.
    /// </summary>
    public void Dispose()
    {
        _dbConnection.Dispose();
    }
}