using System.Data;
using Garden.DataAccess.DataAccessObjects.Interfaces;
using Garden.Models;
using Moq;
using NUnit.Framework;
using System.Data.Common;

namespace Garden.Repositories.Tests;

/// <summary>
/// Class containing unit tests for the <see cref="GardenPlotRepository"/> class.
/// </summary>
[TestFixture]
[FixtureLifeCycle(LifeCycle.InstancePerTestCase)]
public class GardenPlotRepositoryTests
{
    private readonly GardenPlotRepository _gardenPlotRepository;

    private readonly Mock<IGardenPlotDao> _gardenPlotDaoMock;
    private readonly Mock<IDbTransaction> _dbTransactionMock;

    /// <summary>
    /// Only constructor.
    /// </summary>
    public GardenPlotRepositoryTests()
    {
        _gardenPlotDaoMock = new Mock<IGardenPlotDao>(MockBehavior.Strict);
        _dbTransactionMock = new Mock<IDbTransaction>(MockBehavior.Strict);

        _gardenPlotRepository = new GardenPlotRepository(_gardenPlotDaoMock.Object);
    }

    /// <summary>
    /// Function that is run after each test.
    /// </summary>
    [TearDown]
    public void TearDown()
    {
        _gardenPlotDaoMock.VerifyAll();
        _dbTransactionMock.VerifyAll();
    }

    #region GetAllAsync Tests

    /// <summary>
    /// Tests that <see cref="GardenPlotRepository.GetAllAsync"/> returns all garden plots successfully.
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
        var createdAt1 = DateTime.UtcNow.AddDays(-10);
        var updatedAt1 = DateTime.UtcNow;

        var gardenPlot1 = new GardenPlot
        {
            Id = id1,
            Name = name1,
            TotalAreaSquareFoot = totalAreaSquareFoot1,
            TrueNorthDegrees = northDegrees1,
            Latitude = latitude1,
            Longitude = longitude1,
            Notes = notes1,
            Description = description1,
            Created = createdAt1,
            Updated = updatedAt1,
        };

        var id2 = Guid.NewGuid();
        var name2 = "Test Garden Plot 2";
        var totalAreaSquareFoot2 = 750m;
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
            TotalAreaSquareFoot = totalAreaSquareFoot2,
            TrueNorthDegrees = northDegrees2,
            Latitude = latitude2,
            Longitude = longitude2,
            Notes = notes2,
            Description = description2,
            Created = createdAt2,
            Updated = updatedAt2,
        };

        var gardenPlots = new List<GardenPlot> { gardenPlot1, gardenPlot2 };

        _gardenPlotDaoMock.Setup(mock => mock.GetAllAsync(_dbTransactionMock.Object))
            .ReturnsAsync(gardenPlots)
            .Verifiable(Times.Once);

        #endregion Setup

        var result = await _gardenPlotRepository.GetAllAsync(_dbTransactionMock.Object);

        Assert.That(result, Is.Not.Null);
        Assert.That(result.Count, Is.EqualTo(2));

        var gardenPlot1Result = result.SingleOrDefault(gardenPlot => gardenPlot.Id == id1);
        var gardenPlot2Result = result.SingleOrDefault(gardenPlot => gardenPlot.Id == id2);

        Assert.That(gardenPlot1Result, Is.Not.Null);
        Assert.That(gardenPlot2Result, Is.Not.Null);
        Assert.That(gardenPlot1Result!.Name, Is.EqualTo(name1));
        Assert.That(gardenPlot2Result.Name, Is.EqualTo(name2));

    }

    /// <summary>
    /// Tests that <see cref="GardenPlotRepository.GetAllAsync"/> returns an empty list when no garden plots exist.
    /// </summary>
    [Test]
    public async Task GetAllAsync_ReturnsEmptyListWhenNoData_SuccessTest()
    {
        #region Setup

        var returnedGardenPlots = new List<GardenPlot>();
        _gardenPlotDaoMock.Setup(mock => mock.GetAllAsync(_dbTransactionMock.Object))
            .ReturnsAsync(returnedGardenPlots)
            .Verifiable(Times.Once);

        #endregion Setup

        var result = await _gardenPlotRepository.GetAllAsync(_dbTransactionMock.Object);

        Assert.That(result, Is.Not.Null);
        Assert.That(result.Count, Is.EqualTo(0));

    }

    #endregion GetAllAsync Tests

    #region GetByIdAsync Tests

    /// <summary>
    /// Tests that <see cref="GardenPlotRepository.GetByIdAsync"/> returns a garden plot successfully when found.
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
        var createdAt = DateTime.UtcNow.AddDays(-10);
        var updatedAt = DateTime.UtcNow;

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
            Created = createdAt,
            Updated = updatedAt,
        };

        _gardenPlotDaoMock.Setup(mock => mock.GetByIdAsync(id, _dbTransactionMock.Object))
            .ReturnsAsync(gardenPlot)
            .Verifiable(Times.Once);

        #endregion Setup

        var result = await _gardenPlotRepository.GetByIdAsync(id, _dbTransactionMock.Object);

        Assert.That(result, Is.Not.Null);
        Assert.That(result!.Id, Is.EqualTo(id));
        Assert.That(result.Name, Is.EqualTo(name));
        Assert.That(result.TotalAreaSquareFoot, Is.EqualTo(totalAreaSquareFoot));

    }

    /// <summary>
    /// Tests that <see cref="GardenPlotRepository.GetByIdAsync"/> returns null when garden plot is not found.
    /// </summary>
    [Test]
    public async Task GetByIdAsync_ReturnsNullWhenNotExists_SuccessTest()
    {
        #region Setup

        var id = Guid.NewGuid(); // Non-existent ID

        _gardenPlotDaoMock.Setup(mock => mock.GetByIdAsync(id, _dbTransactionMock.Object))
            .ReturnsAsync((GardenPlot?)null)
            .Verifiable(Times.Once);

        #endregion Setup

        var result = await _gardenPlotRepository.GetByIdAsync(id, _dbTransactionMock.Object);

        Assert.That(result, Is.Null);

    }

    #endregion GetByIdAsync Tests

    #region GetByLatLonApproximatelyAsync Tests

    /// <summary>
    /// Tests that <see cref="GardenPlotRepository.GetByLatLonApproximatelyAsync"/> returns a garden plot when found within tolerance.
    /// </summary>
    [Test]
    public async Task GetByLatLonApproximatelyAsync_ReturnsGardenPlot_SuccessTest()
    {
        #region Setup

        var targetLatitude = 40.7128m;
        var targetLongitude = -74.0060m;

        var foundLatitude = 40.7138m;
        var foundLongitude = -74.0050m;
        var foundId = Guid.NewGuid();
        var foundName = "Test Garden Plot";

        var gardenPlot = new GardenPlot
        {
            Id = foundId,
            Name = foundName,
            Latitude = foundLatitude,
            Longitude = foundLongitude,
            TrueNorthDegrees = 45m,
            TotalAreaSquareFoot = 500m,
            Notes = "Test notes",
            Description = "Test description",
            Created = DateTime.UtcNow.AddDays(-10),
            Updated = DateTime.UtcNow,
        };

        _gardenPlotDaoMock.Setup(mock => mock.GetByLatLonApproximatelyAsync(targetLatitude, targetLongitude, _dbTransactionMock.Object))
            .ReturnsAsync(gardenPlot)
            .Verifiable(Times.Once);

        #endregion Setup

        var result = await _gardenPlotRepository.GetByLatLonApproximatelyAsync(targetLatitude, targetLongitude, _dbTransactionMock.Object);

        Assert.That(result, Is.Not.Null);
        Assert.That(result!.Id, Is.EqualTo(foundId));
        Assert.That(result.Name, Is.EqualTo(foundName));

    }

    /// <summary>
    /// Tests that <see cref="GardenPlotRepository.GetByLatLonApproximatelyAsync"/> returns null when garden plot is not found within tolerance.
    /// </summary>
    [Test]
    public async Task GetByLatLonApproximatelyAsync_ReturnsNullWhenNotExists_SuccessTest()
    {
        #region Setup

        var targetLatitude = 40.7128m;
        var targetLongitude = -74.0060m;

        _gardenPlotDaoMock.Setup(mock => mock.GetByLatLonApproximatelyAsync(targetLatitude, targetLongitude, _dbTransactionMock.Object))
            .ReturnsAsync((GardenPlot?)null)
            .Verifiable(Times.Once);

        #endregion Setup

        var result = await _gardenPlotRepository.GetByLatLonApproximatelyAsync(targetLatitude, targetLongitude, _dbTransactionMock.Object);

        Assert.That(result, Is.Null);

    }

    #endregion GetByLatLonApproximatelyAsync Tests

    #region CreateAsync Tests

    /// <summary>
    /// Tests that <see cref="GardenPlotRepository.CreateAsync"/> creates a garden plot successfully.
    /// </summary>
    [Test]
    public async Task CreateAsync_CreatesGardenPlot_SuccessTest()
    {
        #region Setup

        var id = Guid.NewGuid();
        var name = "New Garden Plot";
        var totalAreaSquareFoot = 1000m;

        var newGardenPlot = new GardenPlot { Name = name, TotalAreaSquareFoot = totalAreaSquareFoot };
        var createdGardenPlot = new GardenPlot { Id = id, Name = name, TotalAreaSquareFoot = totalAreaSquareFoot };

        _gardenPlotDaoMock.Setup(mock => mock.CreateAsync(newGardenPlot, _dbTransactionMock.Object))
            .ReturnsAsync(createdGardenPlot)
            .Verifiable(Times.Once);

        #endregion Setup

        var result = await _gardenPlotRepository.CreateAsync(newGardenPlot, _dbTransactionMock.Object);

        Assert.That(result, Is.Not.Null);

        Assert.Multiple(() =>
        {
            Assert.That(result.Id, Is.EqualTo(id));
            Assert.That(result.Name, Is.EqualTo(name));
            Assert.That(result.TotalAreaSquareFoot, Is.EqualTo(totalAreaSquareFoot));
        });
    }

    #endregion CreateAsync Tests

    #region UpdateAsync Tests

    /// <summary>
    /// Tests that <see cref="GardenPlotRepository.UpdateAsync"/> updates a garden plot successfully.
    /// </summary>
    [Test]
    public async Task UpdateAsync_ReturnsTrueOnSuccess_SuccessTest()
    {
        #region Setup

        var updateGardenPlot = new GardenPlot
        {
            Id = Guid.NewGuid(),
            Name = "Updated Garden Plot",
            TotalAreaSquareFoot = 600m,
            TrueNorthDegrees = 50m,
            Latitude = 40.7200m,
            Longitude = -74.0100m,
            Notes = "Updated notes",
            Description = "Updated description",
            Created = DateTime.UtcNow.AddDays(-10),
            Updated = DateTime.UtcNow,
        };

        _gardenPlotDaoMock.Setup(mock => mock.UpdateAsync(updateGardenPlot, _dbTransactionMock.Object))
            .ReturnsAsync(true)
            .Verifiable(Times.Once);

        #endregion Setup

        var result = await _gardenPlotRepository.UpdateAsync(updateGardenPlot, _dbTransactionMock.Object);

        Assert.That(result, Is.True);

    }

    /// <summary>
    /// Tests that <see cref="GardenPlotRepository.UpdateAsync"/> returns false when update fails.
    /// </summary>
    [Test]
    public async Task UpdateAsync_ReturnsFalseOnFailure_SuccessTest()
    {
        #region Setup

        var updateGardenPlot = new GardenPlot
        {
            Id = Guid.NewGuid(), // Non-existent ID
            Name = "Failed Update",
            TotalAreaSquareFoot = 500m,
            TrueNorthDegrees = 45m,
            Latitude = 40.7128m,
            Longitude = -74.0060m,
            Notes = "Test notes",
            Description = "Test description",
            Created = DateTime.UtcNow.AddDays(-10),
            Updated = DateTime.UtcNow,
        };

        _gardenPlotDaoMock.Setup(mock => mock.UpdateAsync(updateGardenPlot, _dbTransactionMock.Object))
            .ReturnsAsync(false)
            .Verifiable(Times.Once);

        #endregion Setup

        var result = await _gardenPlotRepository.UpdateAsync(updateGardenPlot, _dbTransactionMock.Object);

        Assert.That(result, Is.False);

    }

    #endregion UpdateAsync Tests

    #region DeleteAsync Tests

    /// <summary>
    /// Tests that <see cref="GardenPlotRepository.DeleteAsync"/> deletes a garden plot successfully.
    /// </summary>
    [Test]
    public async Task DeleteAsync_ReturnsTrueOnSuccess_SuccessTest()
    {
        #region Setup

        var id = Guid.NewGuid();

        _gardenPlotDaoMock.Setup(mock => mock.DeleteAsync(id, _dbTransactionMock.Object))
            .ReturnsAsync(true)
            .Verifiable(Times.Once);

        #endregion Setup

        var result = await _gardenPlotRepository.DeleteAsync(id, _dbTransactionMock.Object);

        Assert.That(result, Is.True);

    }

    /// <summary>
    /// Tests that <see cref="GardenPlotRepository.DeleteAsync"/> returns false when deletion fails.
    /// </summary>
    [Test]
    public async Task DeleteAsync_ReturnsFalseOnFailure_SuccessTest()
    {
        #region Setup

        var id = Guid.NewGuid(); // Non-existent ID

        _gardenPlotDaoMock.Setup(mock => mock.DeleteAsync(id, _dbTransactionMock.Object))
            .ReturnsAsync(false)
            .Verifiable(Times.Once);

        #endregion Setup

        var result = await _gardenPlotRepository.DeleteAsync(id, _dbTransactionMock.Object);

        Assert.That(result, Is.False);

    }

    #endregion DeleteAsync Tests

}
