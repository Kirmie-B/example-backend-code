using Garden.DataAccess.DataAccessObjects;
using Garden.Models;
using Moq;
using System.Data;

namespace Garden.DataAccess.Tests;

/// <summary>
/// Class containing unit tests for the <see cref="SubsectionDao"/> class.
/// </summary>
[TestFixture]
[FixtureLifeCycle(LifeCycle.InstancePerTestCase)]
public class SubsectionDaoTests
{
    private const string _selectQuery = $@"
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

    private const string _selectByIdQuery = $@"{_selectQuery}
            WHERE id = @Id";

    private const string _selectByGardenPlotAndTypeQuery = $@"{_selectQuery}
            WHERE garden_plot_id_preferred = @GardenPlotId AND subsection_type_id = @SubsectionTypeId";

    private const string _selectByGeometryQuery = $@"{_selectQuery}
            WHERE geometry = @Geometry";

    private const string _countQuery = @"
            SELECT COUNT(*) AS Count FROM subsection WHERE garden_plot_id_preferred = @GardenPlotId";

    private const string _insertQuery = $@"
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

    private const string _updateQuery = @"
            UPDATE subsection 
            SET garden_plot_id_preferred = @GardenPlotIdPreferred, subsection_type_id = @SubsectionTypeId,
                name = @Name, geometry = @Geometry, area_square_foot = @AreaSquareFoot, notes = @Notes, description = @Description, updated = NOW()
            WHERE id = @Id";

    private const string _deleteQuery = @"
            DELETE FROM subsection 
            WHERE id = @Id";

    private readonly SubsectionDao _subsectionDao;

    private readonly Mock<IDapperWrapper> _dapperWrapperMock;
    private readonly Mock<IDbTransaction> _dbTransactionMock;
    private readonly Mock<IDbConnection> _dbConnectionMock;

    /// <summary>
    /// Only constructor.
    /// </summary>
    public SubsectionDaoTests()
    {
        _dapperWrapperMock = new Mock<IDapperWrapper>(MockBehavior.Strict);
        _dbTransactionMock = new Mock<IDbTransaction>(MockBehavior.Strict);
        _dbConnectionMock = new Mock<IDbConnection>(MockBehavior.Strict);

        _dbTransactionMock.Setup(mock => mock.Connection).Returns(_dbConnectionMock.Object);

        _subsectionDao = new SubsectionDao(_dapperWrapperMock.Object);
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
    /// Tests that <see cref="SubsectionDao.GetAllAsync"/> returns all subsections when multiple values are returned.
    /// </summary>
    [Test]
    public async Task GetAllAsync_ReturnsAllSubsections_SuccessTest()
    {
        #region Setup

        var id1 = Guid.NewGuid();
        var gardenPlotId1 = Guid.NewGuid();
        var subsectionTypeId1 = 1;
        var name1 = "North Subsection";
        var geometry1 = "POLYGON((0 0, 10 0, 10 10, 0 10, 0 0))";
        var areaSquareFoot1 = 1000m;
        var notes1 = "Test notes";
        var description1 = "Test description";
        var created1 = DateTime.UtcNow.AddDays(-10);
        var updated1 = DateTime.UtcNow.AddDays(-9);

        var id2 = Guid.NewGuid();
        var gardenPlotId2 = Guid.NewGuid();
        var subsectionTypeId2 = 2;
        var name2 = "South Subsection";
        var geometry2 = "POLYGON((0 0, 10 0, 10 -10, 0 -10, 0 0))";
        var areaSquareFoot2 = 1500m;
        var notes2 = "Test notes 2";
        var description2 = "Test description 2";
        var created2 = DateTime.UtcNow.AddDays(-5);
        var updated2 = DateTime.UtcNow.AddDays(-4);

        var subsections = new List<Subsection>
        {
            new Subsection
            {
                Id = id1,
                GardenPlotIdPreferred = gardenPlotId1,
                SubsectionTypeId = subsectionTypeId1,
                Name = name1,
                Geometry = geometry1,
                AreaSquareFoot = areaSquareFoot1,
                Notes = notes1,
                Description = description1,
                Created = created1,
                Updated = updated1,
            },
            new Subsection
            {
                Id = id2,
                GardenPlotIdPreferred = gardenPlotId2,
                SubsectionTypeId = subsectionTypeId2,
                Name = name2,
                Geometry = geometry2,
                AreaSquareFoot = areaSquareFoot2,
                Notes = notes2,
                Description = description2,
                Created = created2,
                Updated = updated2,
            },
        };

        _dapperWrapperMock.Setup(mock => mock.QueryAsync<Subsection>(_dbConnectionMock.Object, _selectQuery))
            .ReturnsAsync(subsections)
            .Verifiable(Times.Once);

        #endregion Setup

        var result = await _subsectionDao.GetAllAsync(_dbTransactionMock.Object);

        Assert.That(result.Count, Is.EqualTo(2));

        var subsection1Result = result.SingleOrDefault(subsection => subsection.Id == id1);
        Assert.That(subsection1Result, Is.Not.Null);

        Assert.Multiple(() =>
        {
            Assert.That(subsection1Result.GardenPlotIdPreferred, Is.EqualTo(gardenPlotId1));
            Assert.That(subsection1Result.SubsectionTypeId, Is.EqualTo(subsectionTypeId1));
            Assert.That(subsection1Result.Name, Is.EqualTo(name1));
            Assert.That(subsection1Result.Geometry, Is.EqualTo(geometry1));
            Assert.That(subsection1Result.AreaSquareFoot, Is.EqualTo(areaSquareFoot1));
            Assert.That(subsection1Result.Notes, Is.EqualTo(notes1));
            Assert.That(subsection1Result.Description, Is.EqualTo(description1));
            Assert.That(subsection1Result.Created, Is.EqualTo(created1));
            Assert.That(subsection1Result.Updated, Is.EqualTo(updated1));
        });

        var subsection2Result = result.SingleOrDefault(subsection => subsection.Id == id2);
        Assert.That(subsection2Result, Is.Not.Null);

        Assert.Multiple(() =>
        {
            Assert.That(subsection2Result.GardenPlotIdPreferred, Is.EqualTo(gardenPlotId2));
            Assert.That(subsection2Result.SubsectionTypeId, Is.EqualTo(subsectionTypeId2));
            Assert.That(subsection2Result.Name, Is.EqualTo(name2));
            Assert.That(subsection2Result.Geometry, Is.EqualTo(geometry2));
            Assert.That(subsection2Result.AreaSquareFoot, Is.EqualTo(areaSquareFoot2));
            Assert.That(subsection2Result.Notes, Is.EqualTo(notes2));
            Assert.That(subsection2Result.Description, Is.EqualTo(description2));
            Assert.That(subsection2Result.Created, Is.EqualTo(created2));
            Assert.That(subsection2Result.Updated, Is.EqualTo(updated2));
        });
    }

    /// <summary>
    /// Tests that <see cref="SubsectionDao.GetAllAsync"/> returns an empty list when no subsections exist.
    /// </summary>
    [Test]
    public async Task GetAllAsync_ReturnsEmptyListWhenNoData_SuccessTest()
    {
        #region Setup

        var returnedSubsections = new List<Subsection>();
        _dapperWrapperMock.Setup(mock => mock.QueryAsync<Subsection>(_dbConnectionMock.Object, _selectQuery))
            .ReturnsAsync(returnedSubsections)
            .Verifiable(Times.Once);

        #endregion Setup

        var result = await _subsectionDao.GetAllAsync(_dbTransactionMock.Object);

        Assert.That(result, Is.Empty);
    }

    #endregion GetAllAsync Tests

    #region GetByIdAsync Tests

    /// <summary>
    /// Tests that <see cref="SubsectionDao.GetByIdAsync"/> returns the subsection when found.
    /// </summary>
    [Test]
    public async Task GetByIdAsync_ReturnsSubsection_SuccessTest()
    {
        #region Setup

        var id = Guid.NewGuid();
        var gardenPlotId = Guid.NewGuid();
        var subsectionTypeId = 1;
        var name = "Test Subsection";
        var geometry = "POLYGON((0 0, 10 0, 10 10, 0 10, 0 0))";
        var areaSquareFoot = 1000m;
        var notes = "Test notes";
        var description = "Test description";
        var created = DateTime.UtcNow.AddDays(-10);
        var updated = DateTime.UtcNow;

        var subsection = new Subsection
        {
            Id = id,
            GardenPlotIdPreferred = gardenPlotId,
            SubsectionTypeId = subsectionTypeId,
            Name = name,
            Geometry = geometry,
            AreaSquareFoot = areaSquareFoot,
            Notes = notes,
            Description = description,
            Created = created,
            Updated = updated,
        };

        var expectedParameters = new { Id = id };
        _dapperWrapperMock.Setup(mock => mock.QueryFirstOrDefaultAsync<Subsection>(_dbConnectionMock.Object, _selectByIdQuery,
                DapperParameters.Matching(expectedParameters)))
            .ReturnsAsync(subsection)
            .Verifiable(Times.Once);

        #endregion Setup

        var result = await _subsectionDao.GetByIdAsync(id, _dbTransactionMock.Object);

        Assert.That(result, Is.Not.Null);

        Assert.Multiple(() =>
        {
            Assert.That(result.Id, Is.EqualTo(id));
            Assert.That(result.GardenPlotIdPreferred, Is.EqualTo(gardenPlotId));
            Assert.That(result.SubsectionTypeId, Is.EqualTo(subsectionTypeId));
            Assert.That(result.Name, Is.EqualTo(name));
            Assert.That(result.Geometry, Is.EqualTo(geometry));
            Assert.That(result.AreaSquareFoot, Is.EqualTo(areaSquareFoot));
            Assert.That(result.Notes, Is.EqualTo(notes));
            Assert.That(result.Description, Is.EqualTo(description));
            Assert.That(result.Created, Is.EqualTo(created));
            Assert.That(result.Updated, Is.EqualTo(updated));
        });
    }

    /// <summary>
    /// Tests that <see cref="SubsectionDao.GetByIdAsync"/> returns null when the subsection is not found.
    /// </summary>
    [Test]
    public async Task GetByIdAsync_ReturnsNullWhenNotExists_SuccessTest()
    {
        #region Setup

        var id = Guid.NewGuid();

        var expectedParameters = new { Id = id };
        _dapperWrapperMock.Setup(mock => mock.QueryFirstOrDefaultAsync<Subsection>(_dbConnectionMock.Object, _selectByIdQuery,
                DapperParameters.Matching(expectedParameters)))
            .ReturnsAsync((Subsection?)null)
            .Verifiable(Times.Once);

        #endregion Setup

        var result = await _subsectionDao.GetByIdAsync(id, _dbTransactionMock.Object);

        Assert.That(result, Is.Null);
    }

    #endregion GetByIdAsync Tests

    #region GetByGardenPlotIdAndSubsectionTypeIdAsync Tests

    /// <summary>
    /// Tests that <see cref="SubsectionDao.GetByGardenPlotIdAndSubsectionTypeIdAsync"/> returns the subsection found for the garden plot and type.
    /// </summary>
    [Test]
    public async Task GetByGardenPlotIdAndSubsectionTypeIdAsync_ReturnsSubsection_SuccessTest()
    {
        #region Setup

        var id = Guid.NewGuid();
        var gardenPlotId = Guid.NewGuid();
        var subsectionTypeId = 3;
        var name = "Test Subsection by Type";
        var geometry = "POLYGON((0 0, 10 0, 10 10, 0 10, 0 0))";
        var areaSquareFoot = 800m;
        var notes = "Test notes";
        var description = "Test description";
        var created = DateTime.UtcNow.AddDays(-8);
        var updated = DateTime.UtcNow;

        var subsection = new Subsection
        {
            Id = id,
            GardenPlotIdPreferred = gardenPlotId,
            SubsectionTypeId = subsectionTypeId,
            Name = name,
            Geometry = geometry,
            AreaSquareFoot = areaSquareFoot,
            Notes = notes,
            Description = description,
            Created = created,
            Updated = updated,
        };

        var expectedParameters = new { GardenPlotId = gardenPlotId, SubsectionTypeId = subsectionTypeId };
        _dapperWrapperMock.Setup(mock => mock.QueryFirstOrDefaultAsync<Subsection>(_dbConnectionMock.Object, _selectByGardenPlotAndTypeQuery,
                DapperParameters.Matching(expectedParameters)))
            .ReturnsAsync(subsection)
            .Verifiable(Times.Once);

        #endregion Setup

        var result = await _subsectionDao.GetByGardenPlotIdAndSubsectionTypeIdAsync(gardenPlotId, subsectionTypeId, _dbTransactionMock.Object);

        Assert.That(result, Is.Not.Null);

        Assert.Multiple(() =>
        {
            Assert.That(result.Id, Is.EqualTo(id));
            Assert.That(result.GardenPlotIdPreferred, Is.EqualTo(gardenPlotId));
            Assert.That(result.SubsectionTypeId, Is.EqualTo(subsectionTypeId));
            Assert.That(result.Name, Is.EqualTo(name));
            Assert.That(result.Geometry, Is.EqualTo(geometry));
            Assert.That(result.AreaSquareFoot, Is.EqualTo(areaSquareFoot));
            Assert.That(result.Notes, Is.EqualTo(notes));
            Assert.That(result.Description, Is.EqualTo(description));
            Assert.That(result.Created, Is.EqualTo(created));
            Assert.That(result.Updated, Is.EqualTo(updated));
        });
    }

    /// <summary>
    /// Tests that <see cref="SubsectionDao.GetByGardenPlotIdAndSubsectionTypeIdAsync"/> returns null when no subsection is found.
    /// </summary>
    [Test]
    public async Task GetByGardenPlotIdAndSubsectionTypeIdAsync_ReturnsNullWhenNotExists_SuccessTest()
    {
        #region Setup

        var gardenPlotId = Guid.NewGuid();
        var subsectionTypeId = 3;

        var expectedParameters = new { GardenPlotId = gardenPlotId, SubsectionTypeId = subsectionTypeId };
        _dapperWrapperMock.Setup(mock => mock.QueryFirstOrDefaultAsync<Subsection>(_dbConnectionMock.Object, _selectByGardenPlotAndTypeQuery,
                DapperParameters.Matching(expectedParameters)))
            .ReturnsAsync((Subsection?)null)
            .Verifiable(Times.Once);

        #endregion Setup

        var result = await _subsectionDao.GetByGardenPlotIdAndSubsectionTypeIdAsync(gardenPlotId, subsectionTypeId, _dbTransactionMock.Object);

        Assert.That(result, Is.Null);
    }

    #endregion GetByGardenPlotIdAndSubsectionTypeIdAsync Tests

    #region GetByGeometryAsync Tests

    /// <summary>
    /// Tests that <see cref="SubsectionDao.GetByGeometryAsync"/> returns the subsection found for the geometry.
    /// </summary>
    [Test]
    public async Task GetByGeometryAsync_ReturnsSubsection_SuccessTest()
    {
        #region Setup

        var id = Guid.NewGuid();
        var gardenPlotId = Guid.NewGuid();
        var subsectionTypeId = 2;
        var name = "Test Subsection by Geometry";
        var geometry = "POLYGON((0 0, 10 0, 10 10, 0 10, 0 0))";
        var areaSquareFoot = 1000m;
        var notes = "Test notes";
        var description = "Test description";
        var created = DateTime.UtcNow.AddDays(-5);
        var updated = DateTime.UtcNow;

        var subsection = new Subsection
        {
            Id = id,
            GardenPlotIdPreferred = gardenPlotId,
            SubsectionTypeId = subsectionTypeId,
            Name = name,
            Geometry = geometry,
            AreaSquareFoot = areaSquareFoot,
            Notes = notes,
            Description = description,
            Created = created,
            Updated = updated,
        };

        var expectedParameters = new { Geometry = geometry };
        _dapperWrapperMock.Setup(mock => mock.QueryFirstOrDefaultAsync<Subsection>(_dbConnectionMock.Object, _selectByGeometryQuery,
                DapperParameters.Matching(expectedParameters)))
            .ReturnsAsync(subsection)
            .Verifiable(Times.Once);

        #endregion Setup

        var result = await _subsectionDao.GetByGeometryAsync(geometry, _dbTransactionMock.Object);

        Assert.That(result, Is.Not.Null);

        Assert.Multiple(() =>
        {
            Assert.That(result.Id, Is.EqualTo(id));
            Assert.That(result.GardenPlotIdPreferred, Is.EqualTo(gardenPlotId));
            Assert.That(result.SubsectionTypeId, Is.EqualTo(subsectionTypeId));
            Assert.That(result.Name, Is.EqualTo(name));
            Assert.That(result.Geometry, Is.EqualTo(geometry));
            Assert.That(result.AreaSquareFoot, Is.EqualTo(areaSquareFoot));
            Assert.That(result.Notes, Is.EqualTo(notes));
            Assert.That(result.Description, Is.EqualTo(description));
            Assert.That(result.Created, Is.EqualTo(created));
            Assert.That(result.Updated, Is.EqualTo(updated));
        });
    }

    /// <summary>
    /// Tests that <see cref="SubsectionDao.GetByGeometryAsync"/> returns null when no subsection has the geometry.
    /// </summary>
    [Test]
    public async Task GetByGeometryAsync_ReturnsNullWhenNotExists_SuccessTest()
    {
        #region Setup

        var geometry = "POLYGON((0 0, 10 0, 10 10, 0 10, 0 0))";

        var expectedParameters = new { Geometry = geometry };
        _dapperWrapperMock.Setup(mock => mock.QueryFirstOrDefaultAsync<Subsection>(_dbConnectionMock.Object, _selectByGeometryQuery,
                DapperParameters.Matching(expectedParameters)))
            .ReturnsAsync((Subsection?)null)
            .Verifiable(Times.Once);

        #endregion Setup

        var result = await _subsectionDao.GetByGeometryAsync(geometry, _dbTransactionMock.Object);

        Assert.That(result, Is.Null);
    }

    #endregion GetByGeometryAsync Tests

    #region CountByGardenPlotIdAsync Tests

    /// <summary>
    /// Tests that <see cref="SubsectionDao.CountByGardenPlotIdAsync"/> returns the number of subsections in the garden plot.
    /// </summary>
    [Test]
    public async Task CountByGardenPlotIdAsync_ReturnsCount_SuccessTest()
    {
        #region Setup

        var gardenPlotId = Guid.NewGuid();
        var count = 7;

        var expectedParameters = new { GardenPlotId = gardenPlotId };
        _dapperWrapperMock.Setup(mock => mock.QueryFirstOrDefaultAsync<int>(_dbConnectionMock.Object, _countQuery,
                DapperParameters.Matching(expectedParameters)))
            .ReturnsAsync(count)
            .Verifiable(Times.Once);

        #endregion Setup

        var result = await _subsectionDao.CountByGardenPlotIdAsync(gardenPlotId, _dbTransactionMock.Object);

        Assert.That(result, Is.EqualTo(count));
    }

    #endregion CountByGardenPlotIdAsync Tests

    #region CreateAsync Tests

    /// <summary>
    /// Tests that <see cref="SubsectionDao.CreateAsync"/> returns the ID generated by the database and never sends one.
    /// </summary>
    [Test]
    public async Task CreateAsync_ReturnsDatabaseGeneratedId_SuccessTest()
    {
        #region Setup

        var generatedId = Guid.NewGuid();
        var gardenPlotId = Guid.NewGuid();
        var subsectionTypeId = 4;
        var name = "East Raised Bed";
        var geometry = "POLYGON((0 0, 10 0, 10 10, 0 10, 0 0))";
        var areaSquareFoot = 100m;
        var notes = "Test notes";
        var description = "Test description";

        // The ID is set here to prove that it is ignored.
        var subsection = new Subsection
        {
            Id = Guid.NewGuid(),
            GardenPlotIdPreferred = gardenPlotId,
            SubsectionTypeId = subsectionTypeId,
            Name = name,
            Geometry = geometry,
            AreaSquareFoot = areaSquareFoot,
            Notes = notes,
            Description = description,
        };

        var expectedParameters = new
        {
            GardenPlotIdPreferred = gardenPlotId,
            SubsectionTypeId = subsectionTypeId,
            Name = name,
            Geometry = geometry,
            AreaSquareFoot = areaSquareFoot,
            Notes = notes,
            Description = description
        };
        var returnedSubsection = new Subsection { Id = generatedId, Name = name };
        _dapperWrapperMock.Setup(mock => mock.QueryFirstOrDefaultAsync<Subsection>(_dbConnectionMock.Object, _insertQuery,
                DapperParameters.Matching(expectedParameters)))
            .ReturnsAsync(returnedSubsection)
            .Verifiable(Times.Once);

        #endregion Setup

        var result = await _subsectionDao.CreateAsync(subsection, _dbTransactionMock.Object);

        Assert.That(result, Is.Not.Null);
        Assert.That(result.Id, Is.EqualTo(generatedId));
    }

    #endregion CreateAsync Tests

    #region UpdateAsync Tests

    /// <summary>
    /// Tests that <see cref="SubsectionDao.UpdateAsync"/> saves all of the values and returns true when a subsection is updated.
    /// </summary>
    [Test]
    public async Task UpdateAsync_ReturnsTrueOnSuccess_SuccessTest()
    {
        #region Setup

        var id = Guid.NewGuid();
        var gardenPlotId = Guid.NewGuid();
        var subsectionTypeId = 5;
        var name = "Updated Subsection";
        var geometry = "POLYGON((0 0, 5 0, 5 5, 0 5, 0 0))";
        var areaSquareFoot = 25m;
        var notes = "Updated notes";
        var description = "Updated description";

        var subsection = new Subsection
        {
            Id = id,
            GardenPlotIdPreferred = gardenPlotId,
            SubsectionTypeId = subsectionTypeId,
            Name = name,
            Geometry = geometry,
            AreaSquareFoot = areaSquareFoot,
            Notes = notes,
            Description = description,
        };

        var expectedParameters = new
        {
            Id = id,
            GardenPlotIdPreferred = gardenPlotId,
            SubsectionTypeId = subsectionTypeId,
            Name = name,
            Geometry = geometry,
            AreaSquareFoot = areaSquareFoot,
            Notes = notes,
            Description = description
        };
        _dapperWrapperMock.Setup(mock => mock.ExecuteAsync(_dbConnectionMock.Object, _updateQuery,
                DapperParameters.Matching(expectedParameters)))
            .ReturnsAsync(1)
            .Verifiable(Times.Once);

        #endregion Setup

        var result = await _subsectionDao.UpdateAsync(subsection, _dbTransactionMock.Object);

        Assert.That(result, Is.True);
    }

    /// <summary>
    /// Tests that <see cref="SubsectionDao.UpdateAsync"/> returns false when there is no subsection to update.
    /// </summary>
    [Test]
    public async Task UpdateAsync_ReturnsFalseWhenNotExists_SuccessTest()
    {
        #region Setup

        var id = Guid.NewGuid();
        var gardenPlotId = Guid.NewGuid();
        var subsectionTypeId = 5;
        var name = "Missing Subsection";
        var geometry = "POLYGON((0 0, 5 0, 5 5, 0 5, 0 0))";

        var subsection = new Subsection
        {
            Id = id,
            GardenPlotIdPreferred = gardenPlotId,
            SubsectionTypeId = subsectionTypeId,
            Name = name,
            Geometry = geometry,
        };

        var expectedParameters = new
        {
            Id = id,
            GardenPlotIdPreferred = gardenPlotId,
            SubsectionTypeId = subsectionTypeId,
            Name = name,
            Geometry = geometry,
            AreaSquareFoot = (decimal?)null,
            Notes = (string?)null,
            Description = (string?)null
        };
        _dapperWrapperMock.Setup(mock => mock.ExecuteAsync(_dbConnectionMock.Object, _updateQuery,
                DapperParameters.Matching(expectedParameters)))
            .ReturnsAsync(0)
            .Verifiable(Times.Once);

        #endregion Setup

        var result = await _subsectionDao.UpdateAsync(subsection, _dbTransactionMock.Object);

        Assert.That(result, Is.False);
    }

    #endregion UpdateAsync Tests

    #region DeleteAsync Tests

    /// <summary>
    /// Tests that <see cref="SubsectionDao.DeleteAsync"/> returns true when the subsection is deleted.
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

        var result = await _subsectionDao.DeleteAsync(id, _dbTransactionMock.Object);

        Assert.That(result, Is.True);
    }

    /// <summary>
    /// Tests that <see cref="SubsectionDao.DeleteAsync"/> returns false when there is no subsection to delete.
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

        var result = await _subsectionDao.DeleteAsync(id, _dbTransactionMock.Object);

        Assert.That(result, Is.False);
    }

    #endregion DeleteAsync Tests
}
