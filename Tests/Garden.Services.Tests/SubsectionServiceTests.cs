using Garden.DataAccess;
using Garden.Models;
using Garden.Repositories.Interfaces;
using Moq;
using System.Data;

namespace Garden.Services.Tests;

/// <summary>
/// Class containing unit tests for the <see cref="SubsectionService"/> class.
/// </summary>
[TestFixture]
[FixtureLifeCycle(LifeCycle.InstancePerTestCase)]
public class SubsectionServiceTests
{
    private readonly SubsectionService _subsectionService;

    private readonly Mock<ISubsectionRepository> _subsectionRepositoryMock;
    private readonly Mock<IDapperDbContext> _dapperDbContextMock;
    private readonly Mock<IDbConnection> _dbConnectionMock;
    private readonly Mock<IDbTransaction> _dbTransactionMock;

    /// <summary>
    /// Only constructor.
    /// </summary>
    public SubsectionServiceTests()
    {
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

        _subsectionService = new SubsectionService(_subsectionRepositoryMock.Object, _dapperDbContextMock.Object);
    }

    /// <summary>
    /// Function that is run after each test.
    /// </summary>
    [TearDown]
    public void TearDown()
    {
        _subsectionRepositoryMock.VerifyAll();
        _dapperDbContextMock.VerifyAll();
        _dbConnectionMock.VerifyAll();
        _dbTransactionMock.VerifyAll();
    }

    #region GetAllAsync Tests

    /// <summary>
    /// Tests that <see cref="SubsectionService.GetAllAsync"/> returns the subsections from the repository without committing.
    /// </summary>
    [Test]
    public async Task GetAllAsync_ReturnsAllSubsections_SuccessTest()
    {
        #region Setup

        var subsections = new List<Subsection> { new Subsection(), new Subsection() };

        _subsectionRepositoryMock.Setup(mock => mock.GetAllAsync(_dbTransactionMock.Object))
            .ReturnsAsync(subsections)
            .Verifiable(Times.Once);

        #endregion Setup

        var result = await _subsectionService.GetAllAsync();

        Assert.That(result, Is.SameAs(subsections));
    }

    /// <summary>
    /// Tests that <see cref="SubsectionService.GetAllAsync"/> returns an empty list when there are no subsections.
    /// </summary>
    [Test]
    public async Task GetAllAsync_ReturnsEmptyListWhenNoData_SuccessTest()
    {
        #region Setup

        var returnedSubsections = new List<Subsection>();
        _subsectionRepositoryMock.Setup(mock => mock.GetAllAsync(_dbTransactionMock.Object))
            .ReturnsAsync(returnedSubsections)
            .Verifiable(Times.Once);

        #endregion Setup

        var result = await _subsectionService.GetAllAsync();

        Assert.That(result, Is.Empty);
    }

    #endregion GetAllAsync Tests

    #region GetByIdAsync Tests

    /// <summary>
    /// Tests that <see cref="SubsectionService.GetByIdAsync"/> returns the subsection from the repository.
    /// </summary>
    [Test]
    public async Task GetByIdAsync_ReturnsSubsection_SuccessTest()
    {
        #region Setup

        var id = Guid.NewGuid();
        var subsection = new Subsection();

        _subsectionRepositoryMock.Setup(mock => mock.GetByIdAsync(id, _dbTransactionMock.Object))
            .ReturnsAsync(subsection)
            .Verifiable(Times.Once);

        #endregion Setup

        var result = await _subsectionService.GetByIdAsync(id);

        Assert.That(result, Is.SameAs(subsection));
    }

    /// <summary>
    /// Tests that <see cref="SubsectionService.GetByIdAsync"/> returns null when the subsection is not found.
    /// </summary>
    [Test]
    public async Task GetByIdAsync_ReturnsNullWhenNotExists_SuccessTest()
    {
        #region Setup

        var id = Guid.NewGuid();

        _subsectionRepositoryMock.Setup(mock => mock.GetByIdAsync(id, _dbTransactionMock.Object))
            .ReturnsAsync((Subsection?)null)
            .Verifiable(Times.Once);

        #endregion Setup

        var result = await _subsectionService.GetByIdAsync(id);

        Assert.That(result, Is.Null);
    }

    #endregion GetByIdAsync Tests

    #region GetByGardenPlotIdAndSubsectionTypeIdAsync Tests

    /// <summary>
    /// Tests that <see cref="SubsectionService.GetByGardenPlotIdAndSubsectionTypeIdAsync"/> returns the subsections found for the garden plot and type.
    /// </summary>
    [Test]
    public async Task GetByGardenPlotIdAndSubsectionTypeIdAsync_ReturnsSubsections_SuccessTest()
    {
        #region Setup

        var gardenPlotId = Guid.NewGuid();
        var subsectionTypeId = 4;
        var subsections = new List<Subsection> { new Subsection(), new Subsection() };

        _subsectionRepositoryMock.Setup(mock => mock.GetByGardenPlotIdAndSubsectionTypeIdAsync(gardenPlotId, subsectionTypeId, _dbTransactionMock.Object))
            .ReturnsAsync(subsections)
            .Verifiable(Times.Once);

        #endregion Setup

        var result = await _subsectionService.GetByGardenPlotIdAndSubsectionTypeIdAsync(gardenPlotId, subsectionTypeId);

        Assert.That(result, Is.SameAs(subsections));
    }

    /// <summary>
    /// Tests that <see cref="SubsectionService.GetByGardenPlotIdAndSubsectionTypeIdAsync"/> returns an empty list when no subsection is found.
    /// </summary>
    [Test]
    public async Task GetByGardenPlotIdAndSubsectionTypeIdAsync_ReturnsEmptyListWhenNotExists_SuccessTest()
    {
        #region Setup

        var gardenPlotId = Guid.NewGuid();
        var subsectionTypeId = 4;

        var returnedSubsections = new List<Subsection>();
        _subsectionRepositoryMock.Setup(mock => mock.GetByGardenPlotIdAndSubsectionTypeIdAsync(gardenPlotId, subsectionTypeId, _dbTransactionMock.Object))
            .ReturnsAsync(returnedSubsections)
            .Verifiable(Times.Once);

        #endregion Setup

        var result = await _subsectionService.GetByGardenPlotIdAndSubsectionTypeIdAsync(gardenPlotId, subsectionTypeId);

        Assert.That(result, Is.Empty);
    }

    #endregion GetByGardenPlotIdAndSubsectionTypeIdAsync Tests

    #region GetByGeometryAsync Tests

    /// <summary>
    /// Tests that <see cref="SubsectionService.GetByGeometryAsync"/> returns the subsection found for the geometry.
    /// </summary>
    [Test]
    public async Task GetByGeometryAsync_ReturnsSubsection_SuccessTest()
    {
        #region Setup

        var geometry = "POLYGON((0 0, 10 0, 10 10, 0 10, 0 0))";
        var subsection = new Subsection();

        _subsectionRepositoryMock.Setup(mock => mock.GetByGeometryAsync(geometry, _dbTransactionMock.Object))
            .ReturnsAsync(subsection)
            .Verifiable(Times.Once);

        #endregion Setup

        var result = await _subsectionService.GetByGeometryAsync(geometry);

        Assert.That(result, Is.SameAs(subsection));
    }

    /// <summary>
    /// Tests that <see cref="SubsectionService.GetByGeometryAsync"/> returns null when no subsection has the geometry.
    /// </summary>
    [Test]
    public async Task GetByGeometryAsync_ReturnsNullWhenNotExists_SuccessTest()
    {
        #region Setup

        var geometry = "POLYGON((0 0, 10 0, 10 10, 0 10, 0 0))";

        _subsectionRepositoryMock.Setup(mock => mock.GetByGeometryAsync(geometry, _dbTransactionMock.Object))
            .ReturnsAsync((Subsection?)null)
            .Verifiable(Times.Once);

        #endregion Setup

        var result = await _subsectionService.GetByGeometryAsync(geometry);

        Assert.That(result, Is.Null);
    }

    #endregion GetByGeometryAsync Tests

    #region CountByGardenPlotIdAsync Tests

    /// <summary>
    /// Tests that <see cref="SubsectionService.CountByGardenPlotIdAsync"/> returns the count from the repository.
    /// </summary>
    [Test]
    public async Task CountByGardenPlotIdAsync_ReturnsCount_SuccessTest()
    {
        #region Setup

        var gardenPlotId = Guid.NewGuid();
        var count = 7;

        _subsectionRepositoryMock.Setup(mock => mock.CountByGardenPlotIdAsync(gardenPlotId, _dbTransactionMock.Object))
            .ReturnsAsync(count)
            .Verifiable(Times.Once);

        #endregion Setup

        var result = await _subsectionService.CountByGardenPlotIdAsync(gardenPlotId);

        Assert.That(result, Is.EqualTo(count));
    }

    #endregion CountByGardenPlotIdAsync Tests

    #region CreateAsync Tests

    /// <summary>
    /// Tests that <see cref="SubsectionService.CreateAsync"/> commits the new subsection and returns it.
    /// </summary>
    [Test]
    public async Task CreateAsync_CommitsAndReturnsSubsection_SuccessTest()
    {
        #region Setup

        var subsection = new Subsection();
        var createdSubsection = new Subsection();

        _subsectionRepositoryMock.Setup(mock => mock.CreateAsync(subsection, _dbTransactionMock.Object))
            .ReturnsAsync(createdSubsection)
            .Verifiable(Times.Once);
        _dbTransactionMock.Setup(mock => mock.Commit()).Verifiable(Times.Once);

        #endregion Setup

        var result = await _subsectionService.CreateAsync(subsection);

        Assert.That(result, Is.SameAs(createdSubsection));
    }

    #endregion CreateAsync Tests

    #region UpdateAsync Tests

    /// <summary>
    /// Tests that <see cref="SubsectionService.UpdateAsync"/> commits the change and returns the saved subsection.
    /// </summary>
    [Test]
    public async Task UpdateAsync_CommitsAndReturnsSubsection_SuccessTest()
    {
        #region Setup

        var id = Guid.NewGuid();
        var subsection = new Subsection { Id = id };
        var updatedSubsection = new Subsection();

        _subsectionRepositoryMock.Setup(mock => mock.UpdateAsync(subsection, _dbTransactionMock.Object))
            .ReturnsAsync(true)
            .Verifiable(Times.Once);
        _subsectionRepositoryMock.Setup(mock => mock.GetByIdAsync(id, _dbTransactionMock.Object))
            .ReturnsAsync(updatedSubsection)
            .Verifiable(Times.Once);
        _dbTransactionMock.Setup(mock => mock.Commit()).Verifiable(Times.Once);

        #endregion Setup

        var result = await _subsectionService.UpdateAsync(subsection);

        Assert.That(result, Is.SameAs(updatedSubsection));
    }

    /// <summary>
    /// Tests that <see cref="SubsectionService.UpdateAsync"/> returns null without committing when the subsection does not exist.
    /// </summary>
    [Test]
    public async Task UpdateAsync_ReturnsNullWhenNotExists_SuccessTest()
    {
        #region Setup

        var subsection = new Subsection { Id = Guid.NewGuid() };

        _subsectionRepositoryMock.Setup(mock => mock.UpdateAsync(subsection, _dbTransactionMock.Object))
            .ReturnsAsync(false)
            .Verifiable(Times.Once);

        #endregion Setup

        var result = await _subsectionService.UpdateAsync(subsection);

        Assert.That(result, Is.Null);
    }

    #endregion UpdateAsync Tests

    #region DeleteAsync Tests

    /// <summary>
    /// Tests that <see cref="SubsectionService.DeleteAsync"/> commits the deletion and returns true.
    /// </summary>
    [Test]
    public async Task DeleteAsync_CommitsAndReturnsTrue_SuccessTest()
    {
        #region Setup

        var id = Guid.NewGuid();

        _subsectionRepositoryMock.Setup(mock => mock.DeleteAsync(id, _dbTransactionMock.Object))
            .ReturnsAsync(true)
            .Verifiable(Times.Once);
        _dbTransactionMock.Setup(mock => mock.Commit()).Verifiable(Times.Once);

        #endregion Setup

        var result = await _subsectionService.DeleteAsync(id);

        Assert.That(result, Is.True);
    }

    /// <summary>
    /// Tests that <see cref="SubsectionService.DeleteAsync"/> returns false when there is no subsection to delete.
    /// </summary>
    [Test]
    public async Task DeleteAsync_ReturnsFalseWhenNotExists_SuccessTest()
    {
        #region Setup

        var id = Guid.NewGuid();

        _subsectionRepositoryMock.Setup(mock => mock.DeleteAsync(id, _dbTransactionMock.Object))
            .ReturnsAsync(false)
            .Verifiable(Times.Once);
        _dbTransactionMock.Setup(mock => mock.Commit()).Verifiable(Times.Once);

        #endregion Setup

        var result = await _subsectionService.DeleteAsync(id);

        Assert.That(result, Is.False);
    }

    #endregion DeleteAsync Tests
}
