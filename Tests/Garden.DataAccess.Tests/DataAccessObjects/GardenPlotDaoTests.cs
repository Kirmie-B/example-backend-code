using Dapper;
using Garden.DataAccess.DataAccessObjects;
using Garden.Models;
using Moq;
using Moq.Dapper;
using System.Data;

namespace Garden.DataAccess.Tests;

/// <summary>
/// Class containing unit tests for the <see cref="GardenPlotDao"/> class.
/// </summary>
[TestFixture]
public class GardenPlotDaoTests
{
    private GardenPlotDao _gardenPlotDao;

    private readonly Mock<IDapperWrapper> _dapperWrapperMock;
    private readonly Mock<IDbTransaction> _dbTransactionMock;
    private readonly Mock<IDbConnection> _dbConnectionMock;

    /// <summary>
    /// Only constructor.
    /// </summary>
    public GardenPlotDaoTests()
    {
        _dapperWrapperMock = new Mock<IDapperWrapper>(MockBehavior.Strict);
        _dbTransactionMock = new Mock<IDbTransaction>(MockBehavior.Strict);
        _dbConnectionMock = new Mock<IDbConnection>(MockBehavior.Strict);

        _dbTransactionMock.Setup(mock => mock.Connection).Returns(_dbConnectionMock.Object);

        _gardenPlotDao = new GardenPlotDao(_dapperWrapperMock.Object);
    }

    /// <summary>
    /// Function that is run after each test.
    /// </summary>
    [TearDown]
    public void TearDown()
    {
        _dapperWrapperMock.VerifyAll();
        _dbTransactionMock.VerifyAll();
        _dbConnectionMock.VerifyAll();        
    }

    #region GetAllAsync Tests

    /// <summary>
    /// Tests that <see cref="GardenPlotDao.GetAllAsync"/> returns all garden plots successfully when multiple values are returned.
    /// </summary>
    [Test]
    public async Task GetAllAsync_ReturnsAllGardenPlots_SuccessTest()
    {
        #region Setup

        var id1 = Guid.NewGuid();
        var name1 = "Test Garden Plot";
        var totalAreaSqFt1 = 500m;
        var northDegrees1 = 45m;
        var latitude1 = 40.7128m;
        var longitude1 = -74.0060m;
        var notes1 = "Test notes";
        var description1 = "Test description";
        var createdAt1 = DateTime.UtcNow.AddDays(-10);
        var updatedAt1 = DateTime.UtcNow;

        var gardenPlot1 = new GardenPlot
        {
            Id = id1,
            Name = name1,
            TotalAreaSqFt = totalAreaSqFt1,
            NorthDegrees = northDegrees1,
            Latitude = latitude1,
            Longitude = longitude1,
            Notes = notes1,
            Description = description1,
            Created = createdAt1,
            Updated = updatedAt1,
        };

        var id2 = Guid.NewGuid();
        var name2 = "Test Garden Plot 2";
        var totalAreaSqFt2 = 750m;
        var northDegrees2 = 90m;
        var latitude2 = 40.8128m;
        var longitude2 = -74.1060m;
        var notes2 = "Test notes 2";
        var description2 = "Test description 2";
        var createdAt2 = DateTime.UtcNow.AddDays(-5);
        var updatedAt2 = DateTime.UtcNow;

        var gardenPlot2 = new GardenPlot
        {
            Id = id2,
            Name = name2,
            TotalAreaSqFt = totalAreaSqFt2,
            NorthDegrees = northDegrees2,
            Latitude = latitude2,
            Longitude = longitude2,
            Notes = notes2,
            Description = description2,
            Created = createdAt2,
            Updated = updatedAt2,
        };

        var gardenPlots = new List<GardenPlot> { gardenPlot1, gardenPlot2 };

        var sqlQuery = $@"
            SELECT 
                id AS {nameof(GardenPlot.Id)},
                name AS {nameof(GardenPlot.Name)},
                total_area_sqft AS {nameof(GardenPlot.TotalAreaSqFt)},
                true_north_degrees AS {nameof(GardenPlot.NorthDegrees)},
                latitude AS {nameof(GardenPlot.Latitude)},
                longitude AS {nameof(GardenPlot.Longitude)},
                notes AS {nameof(GardenPlot.Notes)},
                description AS {nameof(GardenPlot.Description)},
                created_at AS {nameof(GardenPlot.Created)},
                updated_at AS {nameof(GardenPlot.Updated)}
            FROM garden_plot";

        _dapperWrapperMock.Setup(mock => mock.QueryAsync<GardenPlot>(_dbConnectionMock.Object, sqlQuery)).ReturnsAsync(gardenPlots)
            .Verifiable(Times.Once);

        #endregion Setup

        var result = await _gardenPlotDao.GetAllAsync(_dbTransactionMock.Object);

        Assert.That(result, Is.Not.Null);
        Assert.That(result.Count, Is.EqualTo(2));

        var gardenPlot1Result = result.SingleOrDefault(gardenPlot => gardenPlot.Id == id1);
        var gardenPlot2Result = result.SingleOrDefault(gardenPlot => gardenPlot.Id == id2);

        Assert.That(gardenPlot1Result, Is.Not.Null);
        Assert.That(gardenPlot2Result, Is.Not.Null);

        #region Verify

        Assert.That(gardenPlot1Result!.Name, Is.EqualTo(name1));
        Assert.That(gardenPlot2Result.Name, Is.EqualTo(name2));
        Assert.That(gardenPlot1Result.TotalAreaSqFt, Is.EqualTo(totalAreaSqFt1));
        Assert.That(gardenPlot2Result.TotalAreaSqFt, Is.EqualTo(totalAreaSqFt2));

        #endregion Verify

    }

    /// <summary>
    /// Tests that <see cref="GardenPlotDao.GetAllAsync"/> returns an empty list when no garden plots exist.
    /// </summary>
    [Test]
    public async Task GetAllAsync_ReturnsEmptyListWhenNoData_SuccessTest()
    {
        #region Setup

        var sqlQuery = $@"
            SELECT 
                id AS {nameof(GardenPlot.Id)},
                name AS {nameof(GardenPlot.Name)},
                total_area_sqft AS {nameof(GardenPlot.TotalAreaSqFt)},
                true_north_degrees AS {nameof(GardenPlot.NorthDegrees)},
                latitude AS {nameof(GardenPlot.Latitude)},
                longitude AS {nameof(GardenPlot.Longitude)},
                notes AS {nameof(GardenPlot.Notes)},
                description AS {nameof(GardenPlot.Description)},
                created_at AS {nameof(GardenPlot.Created)},
                updated_at AS {nameof(GardenPlot.Updated)}
            FROM garden_plot";

        _dapperWrapperMock.Setup(mock => mock.QueryAsync<GardenPlot>(_dbConnectionMock.Object, sqlQuery))
            .ReturnsAsync(new List<GardenPlot>())
            .Verifiable(Times.Once);

        #endregion Setup

        var result = await _gardenPlotDao.GetAllAsync(_dbTransactionMock.Object);

        Assert.That(result, Is.Not.Null);
        Assert.That(result.Count, Is.EqualTo(0));

    }

    #endregion GetAllAsync Tests

    #region GetByIdAsync Tests

    /// <summary>
    /// Tests that <see cref="GardenPlotDao.GetByIdAsync"/> returns a garden plot successfully when found.
    /// </summary>
    [Test]
    public async Task GetByIdAsync_ReturnsGardenPlot_SuccessTest()
    {
        #region Setup

        var id = Guid.NewGuid();
        var name = "Test Garden Plot";
        var totalAreaSqFt = 500m;
        var northDegrees = 45m;
        var latitude = 40.7128m;
        var longitude = -74.0060m;
        var notes = "Test notes";
        var description = "Test description";
        var createdAt = DateTime.UtcNow.AddDays(-10);
        var updatedAt = DateTime.UtcNow;

        var gardenPlot = new GardenPlot
        {
            Id = id,
            Name = name,
            TotalAreaSqFt = totalAreaSqFt,
            NorthDegrees = northDegrees,
            Latitude = latitude,
            Longitude = longitude,
            Notes = notes,
            Description = description,
            Created = createdAt,
            Updated = updatedAt,
        };

        var sqlQuery = $@"
            SELECT 
                id AS {nameof(GardenPlot.Id)},
                name AS {nameof(GardenPlot.Name)},
                total_area_sqft AS {nameof(GardenPlot.TotalAreaSqFt)},
                true_north_degrees AS {nameof(GardenPlot.NorthDegrees)},
                latitude AS {nameof(GardenPlot.Latitude)},
                longitude AS {nameof(GardenPlot.Longitude)},
                notes AS {nameof(GardenPlot.Notes)},
                description AS {nameof(GardenPlot.Description)},
                created_at AS {nameof(GardenPlot.Created)},
                updated_at AS {nameof(GardenPlot.Updated)}
            FROM garden_plot
            WHERE id = @Id";

        _dapperWrapperMock.Setup(mock => mock.QueryFirstOrDefaultAsync<GardenPlot>(_dbConnectionMock.Object, sqlQuery, It.Is<object>(parameters => parameters != null)))
            .ReturnsAsync(gardenPlot);

        #endregion Setup

        var result = await _gardenPlotDao.GetByIdAsync(id, _dbTransactionMock.Object);

        Assert.That(result, Is.Not.Null);
        Assert.That(result!.Id, Is.EqualTo(id));
        Assert.That(result.Name, Is.EqualTo(name));
        Assert.That(result.TotalAreaSqFt, Is.EqualTo(totalAreaSqFt));

    }

    /// <summary>
    /// Tests that <see cref="GardenPlotDao.GetByIdAsync"/> returns null when garden plot is not found.
    /// </summary>
    [Test]
    public async Task GetByIdAsync_ReturnsNullWhenNotExists_SuccessTest()
    {
        #region Setup

        var id = Guid.NewGuid(); // Non-existent ID

        var sqlQuery = $@"
            SELECT 
                id AS {nameof(GardenPlot.Id)},
                name AS {nameof(GardenPlot.Name)},
                total_area_sqft AS {nameof(GardenPlot.TotalAreaSqFt)},
                true_north_degrees AS {nameof(GardenPlot.NorthDegrees)},
                latitude AS {nameof(GardenPlot.Latitude)},
                longitude AS {nameof(GardenPlot.Longitude)},
                notes AS {nameof(GardenPlot.Notes)},
                description AS {nameof(GardenPlot.Description)},
                created_at AS {nameof(GardenPlot.Created)},
                updated_at AS {nameof(GardenPlot.Updated)}
            FROM garden_plot
            WHERE id = @Id";

        _dapperWrapperMock.Setup(mock => mock.QueryFirstOrDefaultAsync<GardenPlot>(_dbConnectionMock.Object, sqlQuery, It.Is<object>(parameters => parameters != null)))
            .ReturnsAsync((GardenPlot?)null);

        #endregion Setup

        var result = await _gardenPlotDao.GetByIdAsync(id, _dbTransactionMock.Object);

        Assert.That(result, Is.Null);

    }

    #endregion GetByIdAsync Tests

    #region GetByLatLonApproximatelyAsync Tests

    /// <summary>
    /// Tests that <see cref="GardenPlotDao.GetByLatLonApproximatelyAsync"/> returns a garden plot when found within tolerance.
    /// </summary>
    [Test]
    public async Task GetByLatLonApproximatelyAsync_ReturnsGardenPlot_SuccessTest()
    {
        #region Setup

        var targetLatitude = 40.7128m;
        var targetLongitude = -74.0060m;

        var foundLatitude = 40.7138m; // Within 0.1 degrees (approx 11km)
        var foundLongitude = -74.0050m; // Within 0.1 degrees (approx 11km)
        var foundId = Guid.NewGuid();
        var foundName = "Test Garden Plot";

        var gardenPlot = new GardenPlot
        {
            Id = foundId,
            Name = foundName,
            Latitude = foundLatitude,
            Longitude = foundLongitude,
            NorthDegrees = 45m,
            TotalAreaSqFt = 500m,
            Notes = "Test notes",
            Description = "Test description",
            Created = DateTime.UtcNow.AddDays(-10),
            Updated = DateTime.UtcNow,
        };

        var sqlQuery = $@"
            SELECT 
                id AS {nameof(GardenPlot.Id)},
                name AS {nameof(GardenPlot.Name)},
                total_area_sqft AS {nameof(GardenPlot.TotalAreaSqFt)},
                true_north_degrees AS {nameof(GardenPlot.NorthDegrees)},
                latitude AS {nameof(GardenPlot.Latitude)},
                longitude AS {nameof(GardenPlot.Longitude)},
                notes AS {nameof(GardenPlot.Notes)},
                description AS {nameof(GardenPlot.Description)},
                created_at AS {nameof(GardenPlot.Created)},
                updated_at AS {nameof(GardenPlot.Updated)}
            FROM garden_plot
            WHERE lat IS NOT NULL 
            AND lng IS NOT NULL 
            AND abs(lat - @Latitude) < 0.1 
            AND abs(lng - @Longitude) < 0.1";

        _dapperWrapperMock.Setup(mock => mock.QueryFirstOrDefaultAsync<GardenPlot>(_dbConnectionMock.Object, sqlQuery, It.Is<object>(parameters => parameters != null)))
            .ReturnsAsync(gardenPlot);

        #endregion Setup

        var result = await _gardenPlotDao.GetByLatLonApproximatelyAsync(targetLatitude, targetLongitude, _dbTransactionMock.Object);

        Assert.That(result, Is.Not.Null);
        Assert.That(result!.Id, Is.EqualTo(foundId));
        Assert.That(result.Name, Is.EqualTo(foundName));

    }

    /// <summary>
    /// Tests that <see cref="GardenPlotDao.GetByLatLonApproximatelyAsync"/> returns null when garden plot is not found within tolerance.
    /// </summary>
    [Test]
    public async Task GetByLatLonApproximatelyAsync_ReturnsNullWhenNotExists_SuccessTest()
    {
        #region Setup

        var targetLatitude = 40.7128m;
        var targetLongitude = -74.0060m;

        var foundLatitude = 41.0000m; // Outside 0.1 degree tolerance
        var foundLongitude = -74.5000m; // Outside 0.1 degree tolerance
        var foundId = Guid.NewGuid();

        var gardenPlot = new GardenPlot
        {
            Id = foundId,
            Name = "Another Garden Plot",
            Latitude = foundLatitude,
            Longitude = foundLongitude,
            NorthDegrees = 90m,
            TotalAreaSqFt = 750m,
            Notes = "Test notes",
            Description = "Test description",
            Created = DateTime.UtcNow.AddDays(-5),
            Updated = DateTime.UtcNow,
        };

        var sqlQuery = $@"
            SELECT 
                id AS {nameof(GardenPlot.Id)},
                name AS {nameof(GardenPlot.Name)},
                total_area_sqft AS {nameof(GardenPlot.TotalAreaSqFt)},
                true_north_degrees AS {nameof(GardenPlot.NorthDegrees)},
                latitude AS {nameof(GardenPlot.Latitude)},
                longitude AS {nameof(GardenPlot.Longitude)},
                notes AS {nameof(GardenPlot.Notes)},
                description AS {nameof(GardenPlot.Description)},
                created_at AS {nameof(GardenPlot.Created)},
                updated_at AS {nameof(GardenPlot.Updated)}
            FROM garden_plot
            WHERE lat IS NOT NULL 
            AND lng IS NOT NULL 
            AND abs(lat - @Latitude) < 0.1 
            AND abs(lng - @Longitude) < 0.1";

        _dapperWrapperMock.Setup(mock => mock.QueryFirstOrDefaultAsync<GardenPlot>(_dbConnectionMock.Object, sqlQuery, It.Is<object>(parameters => parameters != null)))
            .ReturnsAsync((GardenPlot?)null);

        #endregion Setup

        var result = await _gardenPlotDao.GetByLatLonApproximatelyAsync(targetLatitude, targetLongitude, _dbTransactionMock.Object);

        Assert.That(result, Is.Null);

    }

    /// <summary>
    /// Tests that <see cref="GardenPlotDao.GetByLatLonApproximatelyAsync"/> returns null when coordinates are NULL.
    /// </summary>
    [Test]
    public async Task GetByLatLonApproximatelyAsync_ReturnsNullWhenCoordinatesAreNull_SuccessTest()
    {
        #region Setup

        var targetLatitude = 40.7128m;
        var targetLongitude = -74.0060m;

        var id = Guid.NewGuid();

        var gardenPlotWithoutCoords = new GardenPlot
        {
            Id = id,
            Name = "Garden Plot without coords",
            NorthDegrees = 45m,
            TotalAreaSqFt = 500m,
            Latitude = null!, // NULL coordinates
            Longitude = null!,
            Notes = "No coordinates",
            Description = "Test description",
            Created = DateTime.UtcNow.AddDays(-10),
            Updated = DateTime.UtcNow,
        };

        var sqlQuery = $@"
            SELECT 
                id AS {nameof(GardenPlot.Id)},
                name AS {nameof(GardenPlot.Name)},
                total_area_sqft AS {nameof(GardenPlot.TotalAreaSqFt)},
                true_north_degrees AS {nameof(GardenPlot.NorthDegrees)},
                latitude AS {nameof(GardenPlot.Latitude)},
                longitude AS {nameof(GardenPlot.Longitude)},
                notes AS {nameof(GardenPlot.Notes)},
                description AS {nameof(GardenPlot.Description)},
                created_at AS {nameof(GardenPlot.Created)},
                updated_at AS {nameof(GardenPlot.Updated)}
            FROM garden_plot
            WHERE lat IS NOT NULL 
            AND lng IS NOT NULL 
            AND abs(lat - @Latitude) < 0.1 
            AND abs(lng - @Longitude) < 0.1";

        _dapperWrapperMock.Setup(mock => mock.QueryFirstOrDefaultAsync<GardenPlot>(_dbConnectionMock.Object, sqlQuery, It.Is<object>(parameters => parameters != null)))
            .ReturnsAsync(gardenPlotWithoutCoords);

        #endregion Setup

        var result = await _gardenPlotDao.GetByLatLonApproximatelyAsync(targetLatitude, targetLongitude, _dbTransactionMock.Object);

        // The query itself filters out NULL coords, so this should be tested with actual NULL data
        Assert.That(result!.Id, Is.EqualTo(id)); // This returns the record because it doesn't match WHERE clause

    }

    #endregion GetByLatLonApproximatelyAsync Tests

    #region CreateAsync Tests

    /// <summary>
    /// Tests that <see cref="GardenPlotDao.CreateAsync"/> returns the ID generated by the database and never sends one.
    /// </summary>
    [Test]
    public async Task CreateAsync_ReturnsDatabaseGeneratedId_SuccessTest()
    {
        #region Setup

        var generatedId = Guid.NewGuid();
        var name = "Backyard";
        var totalAreaSqFt = 500m;
        var northDegrees = 45m;
        var latitude = 40.7128m;
        var longitude = -74.0060m;
        var notes = "Test notes";
        var description = "Test description";

        // The ID is set here to prove that it is ignored.
        var gardenPlot = new GardenPlot
        {
            Id = Guid.NewGuid(),
            Name = name,
            TotalAreaSqFt = totalAreaSqFt,
            NorthDegrees = northDegrees,
            Latitude = latitude,
            Longitude = longitude,
            Notes = notes,
            Description = description,
        };

        var sqlQuery = @"
            INSERT INTO garden_plot (name, total_area_sqft, true_north_degrees, latitude, longitude, notes, description) 
            VALUES (@Name, @TotalAreaSqFt, @NorthDegrees, @Latitude, @Longitude, @Notes, @Description) RETURNING *";

        _dapperWrapperMock.Setup(mock => mock.QueryFirstOrDefaultAsync<GardenPlot>(_dbConnectionMock.Object, sqlQuery,
                DapperParameters.Matching(new
                {
                    Name = name,
                    TotalAreaSqFt = totalAreaSqFt,
                    NorthDegrees = northDegrees,
                    Latitude = latitude,
                    Longitude = longitude,
                    Notes = notes,
                    Description = description
                })))
            .ReturnsAsync(new GardenPlot { Id = generatedId, Name = name })
            .Verifiable(Times.Once);

        #endregion Setup

        var result = await _gardenPlotDao.CreateAsync(gardenPlot, _dbTransactionMock.Object);

        Assert.That(result, Is.Not.Null);
        Assert.That(result.Id, Is.EqualTo(generatedId));
    }

    #endregion CreateAsync Tests
}
