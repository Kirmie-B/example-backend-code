using Garden.DataAccess;
using Garden.Models;
using Garden.Repositories.Interfaces;
using Moq;
using System.Data;

namespace Garden.Services.Tests;

/// <summary>
/// Class containing unit tests for the <see cref="GardenPlotService"/> class. A new instance is used for each test so that the
/// commit checks from one test cannot affect another.
/// </summary>
[TestFixture]
[FixtureLifeCycle(LifeCycle.InstancePerTestCase)]
public class GardenPlotServiceTests
{
    private readonly GardenPlotService _gardenPlotService;

    private readonly Mock<IGardenPlotRepository> _gardenPlotRepositoryMock;
    private readonly Mock<ISubsectionRepository> _subsectionRepositoryMock;
    private readonly Mock<IDapperDbContext> _dapperDbContextMock;
    private readonly Mock<IDbConnection> _dbConnectionMock;
    private readonly Mock<IDbTransaction> _dbTransactionMock;

    /// <summary>
    /// Only constructor.
    /// </summary>
    public GardenPlotServiceTests()
    {
        _gardenPlotRepositoryMock = new Mock<IGardenPlotRepository>(MockBehavior.Strict);
        _subsectionRepositoryMock = new Mock<ISubsectionRepository>(MockBehavior.Strict);
        _dapperDbContextMock = new Mock<IDapperDbContext>(MockBehavior.Strict);
        _dbConnectionMock = new Mock<IDbConnection>(MockBehavior.Strict);
        _dbTransactionMock = new Mock<IDbTransaction>(MockBehavior.Strict);

        // Mock the database connection and transaction creation.
        _dapperDbContextMock.Setup(mock => mock.DbConnection).Returns(_dbConnectionMock.Object);
        _dbConnectionMock.Setup(mock => mock.BeginTransaction()).Returns(_dbTransactionMock.Object)
            .Verifiable(Times.Once);
        _dbTransactionMock.Setup(mock => mock.Dispose())
            .Verifiable(Times.Once);

        _gardenPlotService = new GardenPlotService(_gardenPlotRepositoryMock.Object, _subsectionRepositoryMock.Object, _dapperDbContextMock.Object);
    }

    /// <summary>
    /// Function that is run after each test.
    /// </summary>
    [TearDown]
    public void TearDown()
    {
        _gardenPlotRepositoryMock.VerifyAll();
        _subsectionRepositoryMock.VerifyAll();
        _dapperDbContextMock.VerifyAll();
        _dbConnectionMock.VerifyAll();
        _dbTransactionMock.VerifyAll();
    }

    #region GetAllAsync Tests

    /// <summary>
    /// Tests that <see cref="GardenPlotService.GetAllAsync"/> returns the garden plots from the repository without committing.
    /// </summary>
    [Test]
    public async Task GetAllAsync_ReturnsAllGardenPlots_SuccessTest()
    {
        #region Setup

        var gardenPlots = new List<GardenPlot> { new GardenPlot(), new GardenPlot() };

        _gardenPlotRepositoryMock.Setup(mock => mock.GetAllAsync(_dbTransactionMock.Object))
            .ReturnsAsync(gardenPlots)
            .Verifiable(Times.Once);

        #endregion Setup

        var result = await _gardenPlotService.GetAllAsync();

        Assert.That(result, Is.SameAs(gardenPlots));
    }

    /// <summary>
    /// Tests that <see cref="GardenPlotService.GetAllAsync"/> returns an empty list when there are no garden plots.
    /// </summary>
    [Test]
    public async Task GetAllAsync_ReturnsEmptyListWhenNoData_SuccessTest()
    {
        #region Setup

        _gardenPlotRepositoryMock.Setup(mock => mock.GetAllAsync(_dbTransactionMock.Object))
            .ReturnsAsync(new List<GardenPlot>())
            .Verifiable(Times.Once);

        #endregion Setup

        var result = await _gardenPlotService.GetAllAsync();

        Assert.That(result, Is.Empty);
    }

    #endregion GetAllAsync Tests

    #region GetByIdAsync Tests

    /// <summary>
    /// Tests that <see cref="GardenPlotService.GetByIdAsync"/> returns the garden plot from the repository.
    /// </summary>
    [Test]
    public async Task GetByIdAsync_ReturnsGardenPlot_SuccessTest()
    {
        #region Setup

        var id = Guid.NewGuid();
        var gardenPlot = new GardenPlot();

        _gardenPlotRepositoryMock.Setup(mock => mock.GetByIdAsync(id, _dbTransactionMock.Object))
            .ReturnsAsync(gardenPlot)
            .Verifiable(Times.Once);

        #endregion Setup

        var result = await _gardenPlotService.GetByIdAsync(id);

        Assert.That(result, Is.SameAs(gardenPlot));
    }

    /// <summary>
    /// Tests that <see cref="GardenPlotService.GetByIdAsync"/> returns null when the garden plot is not found.
    /// </summary>
    [Test]
    public async Task GetByIdAsync_ReturnsNullWhenNotExists_SuccessTest()
    {
        #region Setup

        var id = Guid.NewGuid();

        _gardenPlotRepositoryMock.Setup(mock => mock.GetByIdAsync(id, _dbTransactionMock.Object))
            .ReturnsAsync((GardenPlot?)null)
            .Verifiable(Times.Once);

        #endregion Setup

        var result = await _gardenPlotService.GetByIdAsync(id);

        Assert.That(result, Is.Null);
    }

    #endregion GetByIdAsync Tests

    #region GetByLatLonApproximatelyAsync Tests

    /// <summary>
    /// Tests that <see cref="GardenPlotService.GetByLatLonApproximatelyAsync"/> searches with the given coordinates and returns the garden plot that is found.
    /// </summary>
    [Test]
    public async Task GetByLatLonApproximatelyAsync_ReturnsGardenPlot_SuccessTest()
    {
        #region Setup

        var latitude = 40.7128m;
        var longitude = -74.0060m;
        var gardenPlot = new GardenPlot();

        _gardenPlotRepositoryMock.Setup(mock => mock.GetByLatLonApproximatelyAsync(latitude, longitude, _dbTransactionMock.Object))
            .ReturnsAsync(gardenPlot)
            .Verifiable(Times.Once);

        #endregion Setup

        var result = await _gardenPlotService.GetByLatLonApproximatelyAsync(latitude, longitude);

        Assert.That(result, Is.SameAs(gardenPlot));
    }

    /// <summary>
    /// Tests that <see cref="GardenPlotService.GetByLatLonApproximatelyAsync"/> returns null when no garden plot is found.
    /// </summary>
    [Test]
    public async Task GetByLatLonApproximatelyAsync_ReturnsNullWhenNotExists_SuccessTest()
    {
        #region Setup

        var latitude = 40.7128m;
        var longitude = -74.0060m;

        _gardenPlotRepositoryMock.Setup(mock => mock.GetByLatLonApproximatelyAsync(latitude, longitude, _dbTransactionMock.Object))
            .ReturnsAsync((GardenPlot?)null)
            .Verifiable(Times.Once);

        #endregion Setup

        var result = await _gardenPlotService.GetByLatLonApproximatelyAsync(latitude, longitude);

        Assert.That(result, Is.Null);
    }

    #endregion GetByLatLonApproximatelyAsync Tests

    #region CreateAsync Tests

    /// <summary>
    /// Tests that <see cref="GardenPlotService.CreateAsync"/> commits the new garden plot and returns it.
    /// </summary>
    [Test]
    public async Task CreateAsync_CommitsAndReturnsGardenPlot_SuccessTest()
    {
        #region Setup

        var id = Guid.NewGuid();
        var gardenPlot = new GardenPlot { Id = id, Name = "Backyard" };
        var createdGardenPlot = new GardenPlot { Id = id, Name = "Backyard" };

        _gardenPlotRepositoryMock.Setup(mock => mock.CreateAsync(gardenPlot, _dbTransactionMock.Object))
            .ReturnsAsync(createdGardenPlot)
            .Verifiable(Times.Once);
        _dbTransactionMock.Setup(mock => mock.Commit()).Verifiable(Times.Once);

        #endregion Setup

        var result = await _gardenPlotService.CreateAsync(gardenPlot);

        Assert.That(result, Is.SameAs(createdGardenPlot));
    }

    #endregion CreateAsync Tests

    #region UpdateAsync Tests

    /// <summary>
    /// Tests that <see cref="GardenPlotService.UpdateAsync"/> commits the change and returns the saved garden plot.
    /// </summary>
    [Test]
    public async Task UpdateAsync_CommitsAndReturnsGardenPlot_SuccessTest()
    {
        #region Setup

        var id = Guid.NewGuid();
        var gardenPlot = new GardenPlot { Id = id, Name = "Front Garden" };
        var updatedGardenPlot = new GardenPlot { Id = id, Name = "Front Garden" };

        _gardenPlotRepositoryMock.Setup(mock => mock.UpdateAsync(gardenPlot, _dbTransactionMock.Object))
            .ReturnsAsync(true)
            .Verifiable(Times.Once);
        _gardenPlotRepositoryMock.Setup(mock => mock.GetByIdAsync(id, _dbTransactionMock.Object))
            .ReturnsAsync(updatedGardenPlot)
            .Verifiable(Times.Once);
        _dbTransactionMock.Setup(mock => mock.Commit()).Verifiable(Times.Once);

        #endregion Setup

        var result = await _gardenPlotService.UpdateAsync(gardenPlot);

        Assert.That(result, Is.SameAs(updatedGardenPlot));
    }

    /// <summary>
    /// Tests that <see cref="GardenPlotService.UpdateAsync"/> returns null without committing when the garden plot does not exist.
    /// </summary>
    [Test]
    public async Task UpdateAsync_ReturnsNullWhenNotExists_SuccessTest()
    {
        #region Setup

        var gardenPlot = new GardenPlot { Id = Guid.NewGuid(), Name = "Missing" };

        _gardenPlotRepositoryMock.Setup(mock => mock.UpdateAsync(gardenPlot, _dbTransactionMock.Object))
            .ReturnsAsync(false)
            .Verifiable(Times.Once);

        #endregion Setup

        var result = await _gardenPlotService.UpdateAsync(gardenPlot);

        Assert.That(result, Is.Null);
    }

    #endregion UpdateAsync Tests

    #region DeleteAsync Tests

    /// <summary>
    /// Tests that <see cref="GardenPlotService.DeleteAsync"/> commits the deletion and returns true.
    /// </summary>
    [Test]
    public async Task DeleteAsync_CommitsAndReturnsTrue_SuccessTest()
    {
        #region Setup

        var id = Guid.NewGuid();

        _gardenPlotRepositoryMock.Setup(mock => mock.DeleteAsync(id, _dbTransactionMock.Object))
            .ReturnsAsync(true)
            .Verifiable(Times.Once);
        _dbTransactionMock.Setup(mock => mock.Commit()).Verifiable(Times.Once);

        #endregion Setup

        var result = await _gardenPlotService.DeleteAsync(id);

        Assert.That(result, Is.True);
    }

    /// <summary>
    /// Tests that <see cref="GardenPlotService.DeleteAsync"/> returns false when there is no garden plot to delete.
    /// </summary>
    [Test]
    public async Task DeleteAsync_ReturnsFalseWhenNotExists_SuccessTest()
    {
        #region Setup

        var id = Guid.NewGuid();

        _gardenPlotRepositoryMock.Setup(mock => mock.DeleteAsync(id, _dbTransactionMock.Object))
            .ReturnsAsync(false)
            .Verifiable(Times.Once);
        _dbTransactionMock.Setup(mock => mock.Commit()).Verifiable(Times.Once);

        #endregion Setup

        var result = await _gardenPlotService.DeleteAsync(id);

        Assert.That(result, Is.False);
    }

    #endregion DeleteAsync Tests
}
