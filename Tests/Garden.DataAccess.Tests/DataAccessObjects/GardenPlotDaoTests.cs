using Garden.DataAccess.DataAccessObjects;
using Garden.Models;
using Moq;
using System.Data;

namespace Garden.DataAccess.Tests;

/// <summary>
/// Class containing unit tests for the <see cref="GardenPlotDao"/> class.
/// </summary>
[TestFixture]
[FixtureLifeCycle(LifeCycle.InstancePerTestCase)]
public class GardenPlotDaoTests
{
    private const string _selectQuery = $@"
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

    private const string _selectByIdQuery = $@"{_selectQuery}
            WHERE id = @Id";

    private const string _selectByLatLonQuery = $@"{_selectQuery}
            WHERE latitude IS NOT NULL 
            AND longitude IS NOT NULL 
            AND abs(latitude - @Latitude) < 0.1 
            AND abs(longitude - @Longitude) < 0.1";

    private const string _insertQuery = $@"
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

    private const string _updateQuery = @"
            UPDATE garden_plot 
            SET name = @Name, total_area_square_foot = @TotalAreaSquareFoot, true_north_degrees = @TrueNorthDegrees,
                latitude = @Latitude, longitude = @Longitude, notes = @Notes, description = @Description, updated = NOW()
            WHERE id = @Id";

    private const string _deleteQuery = @"
            DELETE FROM garden_plot 
            WHERE id = @Id";

    private readonly GardenPlotDao _gardenPlotDao;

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
    /// Tests that <see cref="GardenPlotDao.GetAllAsync"/> returns all garden plots when multiple values are returned.
    /// </summary>
    [Test]
    public async Task GetAllAsync_ReturnsAllGardenPlots_SuccessTest()
    {
        #region Setup

        var id1 = Guid.NewGuid();
        var name1 = "Test Garden Plot";
        var totalAreaSquareFoot1 = 500m;
        var northDegrees1 = 45m;
        var latitude1 = 40.7128m;
        var longitude1 = -74.0060m;
        var notes1 = "Test notes";
        var description1 = "Test description";
        var created1 = DateTime.UtcNow.AddDays(-10);
        var updated1 = DateTime.UtcNow.AddDays(-9);

        var id2 = Guid.NewGuid();
        var name2 = "Test Garden Plot 2";
        var totalAreaSquareFoot2 = 750m;
        var northDegrees2 = 90m;
        var latitude2 = 40.8128m;
        var longitude2 = -74.1060m;
        var notes2 = "Test notes 2";
        var description2 = "Test description 2";
        var created2 = DateTime.UtcNow.AddDays(-5);
        var updated2 = DateTime.UtcNow.AddDays(-4);

        var gardenPlots = new List<GardenPlot>
        {
            new GardenPlot
            {
                Id = id1,
                Name = name1,
                TotalAreaSquareFoot = totalAreaSquareFoot1,
                TrueNorthDegrees = northDegrees1,
                Latitude = latitude1,
                Longitude = longitude1,
                Notes = notes1,
                Description = description1,
                Created = created1,
                Updated = updated1,
            },
            new GardenPlot
            {
                Id = id2,
                Name = name2,
                TotalAreaSquareFoot = totalAreaSquareFoot2,
                TrueNorthDegrees = northDegrees2,
                Latitude = latitude2,
                Longitude = longitude2,
                Notes = notes2,
                Description = description2,
                Created = created2,
                Updated = updated2,
            },
        };

        _dapperWrapperMock.Setup(mock => mock.QueryAsync<GardenPlot>(_dbConnectionMock.Object, _selectQuery))
            .ReturnsAsync(gardenPlots)
            .Verifiable(Times.Once);

        #endregion Setup

        var result = await _gardenPlotDao.GetAllAsync(_dbTransactionMock.Object);

        Assert.That(result.Count, Is.EqualTo(2));

        var gardenPlot1Result = result.SingleOrDefault(gardenPlot => gardenPlot.Id == id1);
        Assert.That(gardenPlot1Result, Is.Not.Null);

        Assert.Multiple(() =>
        {
            Assert.That(gardenPlot1Result.Name, Is.EqualTo(name1));
            Assert.That(gardenPlot1Result.TotalAreaSquareFoot, Is.EqualTo(totalAreaSquareFoot1));
            Assert.That(gardenPlot1Result.TrueNorthDegrees, Is.EqualTo(northDegrees1));
            Assert.That(gardenPlot1Result.Latitude, Is.EqualTo(latitude1));
            Assert.That(gardenPlot1Result.Longitude, Is.EqualTo(longitude1));
            Assert.That(gardenPlot1Result.Notes, Is.EqualTo(notes1));
            Assert.That(gardenPlot1Result.Description, Is.EqualTo(description1));
            Assert.That(gardenPlot1Result.Created, Is.EqualTo(created1));
            Assert.That(gardenPlot1Result.Updated, Is.EqualTo(updated1));
        });

        var gardenPlot2Result = result.SingleOrDefault(gardenPlot => gardenPlot.Id == id2);
        Assert.That(gardenPlot2Result, Is.Not.Null);

        Assert.Multiple(() =>
        {
            Assert.That(gardenPlot2Result.Name, Is.EqualTo(name2));
            Assert.That(gardenPlot2Result.TotalAreaSquareFoot, Is.EqualTo(totalAreaSquareFoot2));
            Assert.That(gardenPlot2Result.TrueNorthDegrees, Is.EqualTo(northDegrees2));
            Assert.That(gardenPlot2Result.Latitude, Is.EqualTo(latitude2));
            Assert.That(gardenPlot2Result.Longitude, Is.EqualTo(longitude2));
            Assert.That(gardenPlot2Result.Notes, Is.EqualTo(notes2));
            Assert.That(gardenPlot2Result.Description, Is.EqualTo(description2));
            Assert.That(gardenPlot2Result.Created, Is.EqualTo(created2));
            Assert.That(gardenPlot2Result.Updated, Is.EqualTo(updated2));
        });
    }

    /// <summary>
    /// Tests that <see cref="GardenPlotDao.GetAllAsync"/> returns an empty list when no garden plots exist.
    /// </summary>
    [Test]
    public async Task GetAllAsync_ReturnsEmptyListWhenNoData_SuccessTest()
    {
        #region Setup

        var returnedGardenPlots = new List<GardenPlot>();
        _dapperWrapperMock.Setup(mock => mock.QueryAsync<GardenPlot>(_dbConnectionMock.Object, _selectQuery))
            .ReturnsAsync(returnedGardenPlots)
            .Verifiable(Times.Once);

        #endregion Setup

        var result = await _gardenPlotDao.GetAllAsync(_dbTransactionMock.Object);

        Assert.That(result, Is.Empty);
    }

    #endregion GetAllAsync Tests

    #region GetByIdAsync Tests

    /// <summary>
    /// Tests that <see cref="GardenPlotDao.GetByIdAsync"/> returns the garden plot when found.
    /// </summary>
    [Test]
    public async Task GetByIdAsync_ReturnsGardenPlot_SuccessTest()
    {
        #region Setup

        var id = Guid.NewGuid();
        var name = "Test Garden Plot";
        var totalAreaSquareFoot = 500m;
        var northDegrees = 45m;
        var latitude = 40.7128m;
        var longitude = -74.0060m;
        var notes = "Test notes";
        var description = "Test description";
        var created = DateTime.UtcNow.AddDays(-10);
        var updated = DateTime.UtcNow;

        var gardenPlot = new GardenPlot
        {
            Id = id,
            Name = name,
            TotalAreaSquareFoot = totalAreaSquareFoot,
            TrueNorthDegrees = northDegrees,
            Latitude = latitude,
            Longitude = longitude,
            Notes = notes,
            Description = description,
            Created = created,
            Updated = updated,
        };

        var expectedParameters = new { Id = id };
        _dapperWrapperMock.Setup(mock => mock.QueryFirstOrDefaultAsync<GardenPlot>(_dbConnectionMock.Object, _selectByIdQuery,
                DapperParameters.Matching(expectedParameters)))
            .ReturnsAsync(gardenPlot)
            .Verifiable(Times.Once);

        #endregion Setup

        var result = await _gardenPlotDao.GetByIdAsync(id, _dbTransactionMock.Object);

        Assert.That(result, Is.Not.Null);

        Assert.Multiple(() =>
        {
            Assert.That(result.Id, Is.EqualTo(id));
            Assert.That(result.Name, Is.EqualTo(name));
            Assert.That(result.TotalAreaSquareFoot, Is.EqualTo(totalAreaSquareFoot));
            Assert.That(result.TrueNorthDegrees, Is.EqualTo(northDegrees));
            Assert.That(result.Latitude, Is.EqualTo(latitude));
            Assert.That(result.Longitude, Is.EqualTo(longitude));
            Assert.That(result.Notes, Is.EqualTo(notes));
            Assert.That(result.Description, Is.EqualTo(description));
            Assert.That(result.Created, Is.EqualTo(created));
            Assert.That(result.Updated, Is.EqualTo(updated));
        });
    }

    /// <summary>
    /// Tests that <see cref="GardenPlotDao.GetByIdAsync"/> returns null when the garden plot is not found.
    /// </summary>
    [Test]
    public async Task GetByIdAsync_ReturnsNullWhenNotExists_SuccessTest()
    {
        #region Setup

        var id = Guid.NewGuid();

        var expectedParameters = new { Id = id };
        _dapperWrapperMock.Setup(mock => mock.QueryFirstOrDefaultAsync<GardenPlot>(_dbConnectionMock.Object, _selectByIdQuery,
                DapperParameters.Matching(expectedParameters)))
            .ReturnsAsync((GardenPlot?)null)
            .Verifiable(Times.Once);

        #endregion Setup

        var result = await _gardenPlotDao.GetByIdAsync(id, _dbTransactionMock.Object);

        Assert.That(result, Is.Null);
    }

    #endregion GetByIdAsync Tests

    #region GetByLatLonApproximatelyAsync Tests

    /// <summary>
    /// Tests that <see cref="GardenPlotDao.GetByLatLonApproximatelyAsync"/> searches with the given coordinates and returns the garden plot
    /// that is found.
    /// </summary>
    [Test]
    public async Task GetByLatLonApproximatelyAsync_ReturnsGardenPlot_SuccessTest()
    {
        #region Setup

        var targetLatitude = 40.7128m;
        var targetLongitude = -74.0060m;

        var id = Guid.NewGuid();
        var name = "Test Garden Plot";
        var totalAreaSquareFoot = 500m;
        var northDegrees = 45m;
        var latitude = 40.7138m;
        var longitude = -74.0050m;
        var notes = "Test notes";
        var description = "Test description";
        var created = DateTime.UtcNow.AddDays(-10);
        var updated = DateTime.UtcNow;

        var gardenPlot = new GardenPlot
        {
            Id = id,
            Name = name,
            TotalAreaSquareFoot = totalAreaSquareFoot,
            TrueNorthDegrees = northDegrees,
            Latitude = latitude,
            Longitude = longitude,
            Notes = notes,
            Description = description,
            Created = created,
            Updated = updated,
        };

        var expectedParameters = new { Latitude = targetLatitude, Longitude = targetLongitude };
        _dapperWrapperMock.Setup(mock => mock.QueryFirstOrDefaultAsync<GardenPlot>(_dbConnectionMock.Object, _selectByLatLonQuery,
                DapperParameters.Matching(expectedParameters)))
            .ReturnsAsync(gardenPlot)
            .Verifiable(Times.Once);

        #endregion Setup

        var result = await _gardenPlotDao.GetByLatLonApproximatelyAsync(targetLatitude, targetLongitude, _dbTransactionMock.Object);

        Assert.That(result, Is.Not.Null);

        Assert.Multiple(() =>
        {
            Assert.That(result.Id, Is.EqualTo(id));
            Assert.That(result.Name, Is.EqualTo(name));
            Assert.That(result.TotalAreaSquareFoot, Is.EqualTo(totalAreaSquareFoot));
            Assert.That(result.TrueNorthDegrees, Is.EqualTo(northDegrees));
            Assert.That(result.Latitude, Is.EqualTo(latitude));
            Assert.That(result.Longitude, Is.EqualTo(longitude));
            Assert.That(result.Notes, Is.EqualTo(notes));
            Assert.That(result.Description, Is.EqualTo(description));
            Assert.That(result.Created, Is.EqualTo(created));
            Assert.That(result.Updated, Is.EqualTo(updated));
        });
    }

    /// <summary>
    /// Tests that <see cref="GardenPlotDao.GetByLatLonApproximatelyAsync"/> returns null when no garden plot is found.
    /// </summary>
    [Test]
    public async Task GetByLatLonApproximatelyAsync_ReturnsNullWhenNotExists_SuccessTest()
    {
        #region Setup

        var latitude = 40.7128m;
        var longitude = -74.0060m;

        var expectedParameters = new { Latitude = latitude, Longitude = longitude };
        _dapperWrapperMock.Setup(mock => mock.QueryFirstOrDefaultAsync<GardenPlot>(_dbConnectionMock.Object, _selectByLatLonQuery,
                DapperParameters.Matching(expectedParameters)))
            .ReturnsAsync((GardenPlot?)null)
            .Verifiable(Times.Once);

        #endregion Setup

        var result = await _gardenPlotDao.GetByLatLonApproximatelyAsync(latitude, longitude, _dbTransactionMock.Object);

        Assert.That(result, Is.Null);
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
        var totalAreaSquareFoot = 500m;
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
            TotalAreaSquareFoot = totalAreaSquareFoot,
            TrueNorthDegrees = northDegrees,
            Latitude = latitude,
            Longitude = longitude,
            Notes = notes,
            Description = description,
        };

        var expectedParameters = new
        {
            Name = name,
            TotalAreaSquareFoot = totalAreaSquareFoot,
            TrueNorthDegrees = northDegrees,
            Latitude = latitude,
            Longitude = longitude,
            Notes = notes,
            Description = description
        };
        var returnedGardenPlot = new GardenPlot { Id = generatedId, Name = name };
        _dapperWrapperMock.Setup(mock => mock.QueryFirstOrDefaultAsync<GardenPlot>(_dbConnectionMock.Object, _insertQuery,
                DapperParameters.Matching(expectedParameters)))
            .ReturnsAsync(returnedGardenPlot)
            .Verifiable(Times.Once);

        #endregion Setup

        var result = await _gardenPlotDao.CreateAsync(gardenPlot, _dbTransactionMock.Object);

        Assert.That(result, Is.Not.Null);
        Assert.That(result.Id, Is.EqualTo(generatedId));
    }

    #endregion CreateAsync Tests

    #region UpdateAsync Tests

    /// <summary>
    /// Tests that <see cref="GardenPlotDao.UpdateAsync"/> saves all of the values and returns true when a garden plot is updated.
    /// </summary>
    [Test]
    public async Task UpdateAsync_ReturnsTrueOnSuccess_SuccessTest()
    {
        #region Setup

        var id = Guid.NewGuid();
        var name = "Updated Garden Plot";
        var totalAreaSquareFoot = 600m;
        var northDegrees = 50m;
        var latitude = 40.7200m;
        var longitude = -74.0100m;
        var notes = "Updated notes";
        var description = "Updated description";

        var gardenPlot = new GardenPlot
        {
            Id = id,
            Name = name,
            TotalAreaSquareFoot = totalAreaSquareFoot,
            TrueNorthDegrees = northDegrees,
            Latitude = latitude,
            Longitude = longitude,
            Notes = notes,
            Description = description,
        };

        var expectedParameters = new
        {
            Id = id,
            Name = name,
            TotalAreaSquareFoot = totalAreaSquareFoot,
            TrueNorthDegrees = northDegrees,
            Latitude = latitude,
            Longitude = longitude,
            Notes = notes,
            Description = description
        };
        _dapperWrapperMock.Setup(mock => mock.ExecuteAsync(_dbConnectionMock.Object, _updateQuery,
                DapperParameters.Matching(expectedParameters)))
            .ReturnsAsync(1)
            .Verifiable(Times.Once);

        #endregion Setup

        var result = await _gardenPlotDao.UpdateAsync(gardenPlot, _dbTransactionMock.Object);

        Assert.That(result, Is.True);
    }

    /// <summary>
    /// Tests that <see cref="GardenPlotDao.UpdateAsync"/> returns false when there is no garden plot to update.
    /// </summary>
    [Test]
    public async Task UpdateAsync_ReturnsFalseWhenNotExists_SuccessTest()
    {
        #region Setup

        var id = Guid.NewGuid();
        var name = "Missing Garden Plot";

        var gardenPlot = new GardenPlot { Id = id, Name = name };

        var expectedParameters = new
        {
            Id = id,
            Name = name,
            TotalAreaSquareFoot = (decimal?)null,
            TrueNorthDegrees = (decimal?)null,
            Latitude = (decimal?)null,
            Longitude = (decimal?)null,
            Notes = (string?)null,
            Description = (string?)null
        };
        _dapperWrapperMock.Setup(mock => mock.ExecuteAsync(_dbConnectionMock.Object, _updateQuery,
                DapperParameters.Matching(expectedParameters)))
            .ReturnsAsync(0)
            .Verifiable(Times.Once);

        #endregion Setup

        var result = await _gardenPlotDao.UpdateAsync(gardenPlot, _dbTransactionMock.Object);

        Assert.That(result, Is.False);
    }

    #endregion UpdateAsync Tests

    #region DeleteAsync Tests

    /// <summary>
    /// Tests that <see cref="GardenPlotDao.DeleteAsync"/> returns true when the garden plot is deleted.
    /// </summary>
    [Test]
    public async Task DeleteAsync_ReturnsTrueOnSuccess_SuccessTest()
    {
        #region Setup

        var id = Guid.NewGuid();

        var expectedParameters = new { Id = id };
        _dapperWrapperMock.Setup(mock => mock.ExecuteAsync(_dbConnectionMock.Object, _deleteQuery, DapperParameters.Matching(expectedParameters)))
            .ReturnsAsync(1)
            .Verifiable(Times.Once);

        #endregion Setup

        var result = await _gardenPlotDao.DeleteAsync(id, _dbTransactionMock.Object);

        Assert.That(result, Is.True);
    }

    /// <summary>
    /// Tests that <see cref="GardenPlotDao.DeleteAsync"/> returns false when there is no garden plot to delete.
    /// </summary>
    [Test]
    public async Task DeleteAsync_ReturnsFalseWhenNotExists_SuccessTest()
    {
        #region Setup

        var id = Guid.NewGuid();

        var expectedParameters = new { Id = id };
        _dapperWrapperMock.Setup(mock => mock.ExecuteAsync(_dbConnectionMock.Object, _deleteQuery, DapperParameters.Matching(expectedParameters)))
            .ReturnsAsync(0)
            .Verifiable(Times.Once);

        #endregion Setup

        var result = await _gardenPlotDao.DeleteAsync(id, _dbTransactionMock.Object);

        Assert.That(result, Is.False);
    }

    #endregion DeleteAsync Tests
}
