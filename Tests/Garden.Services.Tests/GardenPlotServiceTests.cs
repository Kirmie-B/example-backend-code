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
        _dbConnectionMock.Setup(mock => mock.BeginTransaction()).Returns(_dbTransactionMock.Object);
        _dbTransactionMock.Setup(mock => mock.Dispose());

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

    #endregion DeleteAsync Tests
}
