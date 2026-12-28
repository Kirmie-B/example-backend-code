using Dapper;
using Garden.DataAccess.DataAccessObjects;
using Garden.Models;
using Moq;
using Moq.Dapper;
using System.Data;

namespace Garden.DataAccess.Tests;

/// <summary>
/// Class containing unit tests for the <see cref="SubsectionDao"/> class.
/// </summary>
[TestFixture]
[FixtureLifeCycle(LifeCycle.InstancePerTestCase)]
public class SubsectionDaoTests
{
    private SubsectionDao _subsectionDao;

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
    /// Tests that <see cref="SubsectionDao.GetAllAsync"/> returns all subsections successfully when multiple values are returned.
    /// </summary>
    [Test]
    public async Task GetAllAsync_ReturnsAllSubsections_SuccessTest()
    {
        #region Setup

        var id1 = Guid.Parse("00000000-0000-0000-0000-000000000001");
        var gardenPlotIdPreferred1 = Guid.NewGuid();
        var subsectionTypeId1 = 1;
        var name1 = "North Subsection";
        var geometry1 = "POLYGON((0 0, 10 0, 10 10, 0 10, 0 0))";
        var areaSqFt1 = 1000m;
        var notes1 = "Test notes";
        var description1 = "Test description";
        var createdAt1 = DateTime.UtcNow.AddDays(-10);
        var updatedAt1 = DateTime.UtcNow;

        var subsection1 = new Subsection
        {
            Id = id1,
            GardenPlotIdPreferred = gardenPlotIdPreferred1,
            SubsectionTypeId = subsectionTypeId1,
            Name = name1,
            Geometry = geometry1,
            AreaSqFt = areaSqFt1,
            Notes = notes1,
            Description = description1,
            Created = createdAt1,
            Updated = updatedAt1,
        };

        var id2 = Guid.Parse("00000000-0000-0000-0000-000000000002");
        var gardenPlotIdPreferred2 = Guid.NewGuid();
        var subsectionTypeId2 = 2;
        var name2 = "South Subsection";
        var geometry2 = "POLYGON((0 0, 10 0, 10 -10, 0 -10, 0 0))";
        var areaSqFt2 = 1500m;
        var notes2 = "Test notes 2";
        var description2 = "Test description 2";
        var createdAt2 = DateTime.UtcNow.AddDays(-5);
        var updatedAt2 = DateTime.UtcNow;

        var subsection2 = new Subsection
        {
            Id = id2,
            GardenPlotIdPreferred = gardenPlotIdPreferred2,
            SubsectionTypeId = subsectionTypeId2,
            Name = name2,
            Geometry = geometry2,
            AreaSqFt = areaSqFt2,
            Notes = notes2,
            Description = description2,
            Created = createdAt2,
            Updated = updatedAt2,
        };

        var subsections = new List<Subsection> { subsection1, subsection2 };

        var sqlQuery = $@"
            SELECT 
                id AS {nameof(Subsection.Id)},
                garden_plot_id_preferred AS {nameof(Subsection.GardenPlotIdPreferred)},
                subsection_type_id AS {nameof(Subsection.SubsectionTypeId)},
                name AS {nameof(Subsection.Name)},
                geometry AS {nameof(Subsection.Geometry)},
                area_sqft AS {nameof(Subsection.AreaSqFt)},
                notes AS {nameof(Subsection.Notes)},
                description AS {nameof(Subsection.Description)},
                created_at AS {nameof(Subsection.Created)},
                updated_at AS {nameof(Subsection.Updated)}
            FROM subsection";

        _dapperWrapperMock.Setup(mock => mock.QueryAsync<Subsection>(_dbConnectionMock.Object, sqlQuery)).ReturnsAsync(subsections)
            .Verifiable(Times.Once);

        #endregion Setup

        var result = await _subsectionDao.GetAllAsync(_dbTransactionMock.Object);

        Assert.That(result, Is.Not.Null);
        Assert.That(result.Count, Is.EqualTo(2));

    }

    /// <summary>
    /// Tests that <see cref="SubsectionDao.GetAllAsync"/> returns an empty list when no subsections exist.
    /// </summary>
    [Test]
    public async Task GetAllAsync_ReturnsEmptyListWhenNoData_SuccessTest()
    {
        #region Setup

        var sqlQuery = $@"
            SELECT 
                id AS {nameof(Subsection.Id)},
                garden_plot_id_preferred AS {nameof(Subsection.GardenPlotIdPreferred)},
                subsection_type_id AS {nameof(Subsection.SubsectionTypeId)},
                name AS {nameof(Subsection.Name)},
                geometry AS {nameof(Subsection.Geometry)},
                area_sqft AS {nameof(Subsection.AreaSqFt)},
                notes AS {nameof(Subsection.Notes)},
                description AS {nameof(Subsection.Description)},
                created_at AS {nameof(Subsection.Created)},
                updated_at AS {nameof(Subsection.Updated)}
            FROM subsection";

        _dapperWrapperMock.Setup(mock => mock.QueryAsync<Subsection>(_dbConnectionMock.Object, sqlQuery))
            .ReturnsAsync(new List<Subsection>())
            .Verifiable(Times.Once);

        #endregion Setup

        var result = await _subsectionDao.GetAllAsync(_dbTransactionMock.Object);

        Assert.That(result, Is.Not.Null);
        Assert.That(result.Count, Is.EqualTo(0));

    }

    #endregion GetAllAsync Tests

    #region GetByIdAsync Tests

    /// <summary>
    /// Tests that <see cref="SubsectionDao.GetByIdAsync"/> returns a subsection successfully when found.
    /// </summary>
    [Test]
    public async Task GetByIdAsync_ReturnsSubsection_SuccessTest()
    {
        #region Setup

        var id = Guid.Parse("00000000-0000-0000-0000-000000000001");
        var gardenPlotIdPreferred = Guid.NewGuid();
        var subsectionTypeId = 1;
        var name = "Test Subsection";
        var geometry = "POLYGON((0 0, 10 0, 10 10, 0 10, 0 0))";
        var areaSqFt = 1000m;
        var notes = "Test notes";
        var description = "Test description";
        var createdAt = DateTime.UtcNow.AddDays(-10);
        var updatedAt = DateTime.UtcNow;

        var subsection = new Subsection
        {
            Id = id,
            GardenPlotIdPreferred = gardenPlotIdPreferred,
            SubsectionTypeId = subsectionTypeId,
            Name = name,
            Geometry = geometry,
            AreaSqFt = areaSqFt,
            Notes = notes,
            Description = description,
            Created = createdAt,
            Updated = updatedAt,
        };

        var sqlQuery = $@"
            SELECT 
                id AS {nameof(Subsection.Id)},
                garden_plot_id_preferred AS {nameof(Subsection.GardenPlotIdPreferred)},
                subsection_type_id AS {nameof(Subsection.SubsectionTypeId)},
                name AS {nameof(Subsection.Name)},
                geometry AS {nameof(Subsection.Geometry)},
                area_sqft AS {nameof(Subsection.AreaSqFt)},
                notes AS {nameof(Subsection.Notes)},
                description AS {nameof(Subsection.Description)},
                created_at AS {nameof(Subsection.Created)},
                updated_at AS {nameof(Subsection.Updated)}
            FROM subsection
            WHERE id = @Id";

        _dapperWrapperMock.Setup(mock => mock.QueryFirstOrDefaultAsync<Subsection>(_dbConnectionMock.Object, sqlQuery, It.Is<object>(parameters => parameters != null)))
            .ReturnsAsync(subsection);

        #endregion Setup

        var result = await _subsectionDao.GetByIdAsync(id, _dbTransactionMock.Object);

        Assert.That(result, Is.Not.Null);
        Assert.That(result!.Id, Is.EqualTo(id));
        Assert.That(result.Name, Is.EqualTo(name));
        Assert.That(result.AreaSqFt, Is.EqualTo(areaSqFt));

    }

    /// <summary>
    /// Tests that <see cref="SubsectionDao.GetByIdAsync"/> returns null when subsection is not found.
    /// </summary>
    [Test]
    public async Task GetByIdAsync_ReturnsNullWhenNotExists_SuccessTest()
    {
        #region Setup

        var id = Guid.NewGuid(); // Non-existent ID

        var sqlQuery = $@"
            SELECT 
                id AS {nameof(Subsection.Id)},
                garden_plot_id_preferred AS {nameof(Subsection.GardenPlotIdPreferred)},
                subsection_type_id AS {nameof(Subsection.SubsectionTypeId)},
                name AS {nameof(Subsection.Name)},
                geometry AS {nameof(Subsection.Geometry)},
                area_sqft AS {nameof(Subsection.AreaSqFt)},
                notes AS {nameof(Subsection.Notes)},
                description AS {nameof(Subsection.Description)},
                created_at AS {nameof(Subsection.Created)},
                updated_at AS {nameof(Subsection.Updated)}
            FROM subsection
            WHERE id = @Id";

        _dapperWrapperMock.Setup(mock => mock.QueryFirstOrDefaultAsync<Subsection>(_dbConnectionMock.Object, sqlQuery, It.Is<object>(parameters => parameters != null)))
            .ReturnsAsync((Subsection?)null);

        #endregion Setup

        var result = await _subsectionDao.GetByIdAsync(id, _dbTransactionMock.Object);

        Assert.That(result, Is.Null);

    }

    #endregion GetByIdAsync Tests

    #region GetByIdGardenPlotTypeAsync Tests

    /// <summary>
    /// Tests that <see cref="SubsectionDao.GetByIdGardenPlotTypeAsync"/> returns a subsection when found by garden plot and type ID.
    /// </summary>
    [Test]
    public async Task GetByIdGardenPlotTypeAsync_ReturnsSubsection_SuccessTest()
    {
        #region Setup

        var gardenPlotId = Guid.NewGuid();
        var subsectionTypeId = 1;
        var subsectionId = Guid.Parse("00000000-0000-0000-0000-000000000005");
        var name = "Test Subsection by Type";
        var geometry = "POLYGON((0 0, 10 0, 10 10, 0 10, 0 0))";
        var areaSqFt = 800m;

        var subsection = new Subsection
        {
            Id = subsectionId,
            GardenPlotIdPreferred = gardenPlotId,
            SubsectionTypeId = subsectionTypeId,
            Name = name,
            Geometry = geometry,
            AreaSqFt = areaSqFt,
            Notes = "Test notes",
            Description = "Test description",
            Created = DateTime.UtcNow.AddDays(-8),
            Updated = DateTime.UtcNow,
        };

        var sqlQuery = $@"
            SELECT 
                id AS {nameof(Subsection.Id)},
                garden_plot_id_preferred AS {nameof(Subsection.GardenPlotIdPreferred)},
                subsection_type_id AS {nameof(Subsection.SubsectionTypeId)},
                name AS {nameof(Subsection.Name)},
                geometry AS {nameof(Subsection.Geometry)},
                area_sqft AS {nameof(Subsection.AreaSqFt)},
                notes AS {nameof(Subsection.Notes)},
                description AS {nameof(Subsection.Description)},
                created_at AS {nameof(Subsection.Created)},
                updated_at AS {nameof(Subsection.Updated)}
            FROM subsection
            WHERE garden_plot_id_preferred = @GardenPlotId AND subsection_type_id = @SectionTypeId";

        _dapperWrapperMock.Setup(mock => mock.QueryFirstOrDefaultAsync<Subsection>(_dbConnectionMock.Object, sqlQuery, It.Is<object>(parameters => parameters != null)))
            .ReturnsAsync(subsection);

        #endregion Setup

        var result = await _subsectionDao.GetByIdGardenPlotTypeAsync(gardenPlotId, subsectionTypeId, _dbTransactionMock.Object);

        Assert.That(result, Is.Not.Null);
        Assert.That(result!.Id, Is.EqualTo(subsectionId));
        Assert.That(result.GardenPlotIdPreferred, Is.EqualTo(gardenPlotId));
        Assert.That(result.SubsectionTypeId, Is.EqualTo(subsectionTypeId));

    }

    /// <summary>
    /// Tests that <see cref="SubsectionDao.GetByIdGardenPlotTypeAsync"/> returns null when no subsection found by type.
    /// </summary>
    [Test]
    public async Task GetByIdGardenPlotTypeAsync_ReturnsNullWhenNotExists_SuccessTest()
    {
        #region Setup

        var gardenPlotId = Guid.NewGuid(); // Non-existent combination

        var sqlQuery = $@"
            SELECT 
                id AS {nameof(Subsection.Id)},
                garden_plot_id_preferred AS {nameof(Subsection.GardenPlotIdPreferred)},
                subsection_type_id AS {nameof(Subsection.SubsectionTypeId)},
                name AS {nameof(Subsection.Name)},
                geometry AS {nameof(Subsection.Geometry)},
                area_sqft AS {nameof(Subsection.AreaSqFt)},
                notes AS {nameof(Subsection.Notes)},
                description AS {nameof(Subsection.Description)},
                created_at AS {nameof(Subsection.Created)},
                updated_at AS {nameof(Subsection.Updated)}
            FROM subsection
            WHERE garden_plot_id_preferred = @GardenPlotId AND subsection_type_id = @SectionTypeId";

        _dapperWrapperMock.Setup(mock => mock.QueryFirstOrDefaultAsync<Subsection>(_dbConnectionMock.Object, sqlQuery, It.Is<object>(parameters => parameters != null)))
            .ReturnsAsync((Subsection?)null);

        #endregion Setup

        var result = await _subsectionDao.GetByIdGardenPlotTypeAsync(gardenPlotId, 1, _dbTransactionMock.Object);

        Assert.That(result, Is.Null);

    }

    #endregion GetByIdGardenPlotTypeAsync Tests

    #region GetByGeometryAsync Tests

    /// <summary>
    /// Tests that <see cref="SubsectionDao.GetByGeometryAsync"/> returns a subsection when geometry matches.
    /// </summary>
    [Test]
    public async Task GetByGeometryAsync_ReturnsSubsection_SuccessTest()
    {
        #region Setup

        var geometry = "POLYGON((0 0, 10 0, 10 10, 0 10, 0 0))";
        var subsectionId = Guid.Parse("00000000-0000-0000-0000-000000000010");
        var name = "Test Subsection by Geometry";
        var areaSqFt = 1000m;

        var subsection = new Subsection
        {
            Id = subsectionId,
            GardenPlotIdPreferred = Guid.NewGuid(),
            SubsectionTypeId = 2,
            Name = name,
            Geometry = geometry,
            AreaSqFt = areaSqFt,
            Notes = "Test notes",
            Description = "Test description",
            Created = DateTime.UtcNow.AddDays(-5),
            Updated = DateTime.UtcNow,
        };

        var sqlQuery = $@"
            SELECT 
                id AS {nameof(Subsection.Id)},
                garden_plot_id_preferred AS {nameof(Subsection.GardenPlotIdPreferred)},
                subsection_type_id AS {nameof(Subsection.SubsectionTypeId)},
                name AS {nameof(Subsection.Name)},
                geometry AS {nameof(Subsection.Geometry)},
                area_sqft AS {nameof(Subsection.AreaSqFt)},
                notes AS {nameof(Subsection.Notes)},
                description AS {nameof(Subsection.Description)},
                created_at AS {nameof(Subsection.Created)},
                updated_at AS {nameof(Subsection.Updated)}
            FROM subsection
            WHERE geometry = @Geometry";

        _dapperWrapperMock.Setup(mock => mock.QueryFirstOrDefaultAsync<Subsection>(_dbConnectionMock.Object, sqlQuery, It.Is<object>(parameters => parameters != null)))
            .ReturnsAsync(subsection);

        #endregion Setup

        var result = await _subsectionDao.GetByGeometryAsync(geometry, _dbTransactionMock.Object);

        Assert.That(result, Is.Not.Null);
        Assert.That(result!.Id, Is.EqualTo(subsectionId));
        Assert.That(result.Name, Is.EqualTo(name));

    }

    /// <summary>
    /// Tests that <see cref="SubsectionDao.GetByGeometryAsync"/> returns null when geometry does not match.
    /// </summary>
    [Test]
    public async Task GetByGeometryAsync_ReturnsNullWhenNotExists_SuccessTest()
    {
        #region Setup

        var geometry = "POLYGON((0 0, 10 0, 10 10, 0 10, 0 0))";
        var subsectionId = Guid.Parse("00000000-0000-0000-0000-000000000099");

        var sqlQuery = $@"
            SELECT 
                id AS {nameof(Subsection.Id)},
                garden_plot_id_preferred AS {nameof(Subsection.GardenPlotIdPreferred)},
                subsection_type_id AS {nameof(Subsection.SubsectionTypeId)},
                name AS {nameof(Subsection.Name)},
                geometry AS {nameof(Subsection.Geometry)},
                area_sqft AS {nameof(Subsection.AreaSqFt)},
                notes AS {nameof(Subsection.Notes)},
                description AS {nameof(Subsection.Description)},
                created_at AS {nameof(Subsection.Created)},
                updated_at AS {nameof(Subsection.Updated)}
            FROM subsection
            WHERE geometry = @Geometry";

        _dapperWrapperMock.Setup(mock => mock.QueryFirstOrDefaultAsync<Subsection>(_dbConnectionMock.Object, sqlQuery, It.Is<object>(parameters => parameters != null)))
            .ReturnsAsync((Subsection?)null);

        #endregion Setup

        var result = await _subsectionDao.GetByGeometryAsync(geometry, _dbTransactionMock.Object);

        Assert.That(result, Is.Null);

    }

    #endregion GetByGeometryAsync Tests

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
        var areaSqFt = 100m;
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
            AreaSqFt = areaSqFt,
            Notes = notes,
            Description = description,
        };

        var sqlQuery = @"
            INSERT INTO subsection (garden_plot_id_preferred, subsection_type_id, name, geometry, area_sqft, notes, description) 
            VALUES (@GardenPlotIdPreferred, @SectionTypeId, @Name, @Geometry, @AreaSqFt, @Notes, @Description) RETURNING *";

        _dapperWrapperMock.Setup(mock => mock.QueryFirstOrDefaultAsync<Subsection>(_dbConnectionMock.Object, sqlQuery,
                DapperParameters.Matching(new
                {
                    GardenPlotIdPreferred = gardenPlotId,
                    SectionTypeId = subsectionTypeId,
                    Name = name,
                    Geometry = geometry,
                    AreaSqFt = areaSqFt,
                    Notes = notes,
                    Description = description
                })))
            .ReturnsAsync(new Subsection { Id = generatedId, Name = name })
            .Verifiable(Times.Once);

        #endregion Setup

        var result = await _subsectionDao.CreateAsync(subsection, _dbTransactionMock.Object);

        Assert.That(result, Is.Not.Null);
        Assert.That(result.Id, Is.EqualTo(generatedId));
    }

    #endregion CreateAsync Tests
}
