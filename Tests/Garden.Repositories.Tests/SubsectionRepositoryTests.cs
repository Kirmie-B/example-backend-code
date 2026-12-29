using Garden.DataAccess.DataAccessObjects.Interfaces;
using Garden.Models;
using Moq;
using NUnit.Framework;
using System.Data;

namespace Garden.Repositories.Tests;

/// <summary>
/// Class containing unit tests for the <see cref="SubsectionRepository"/> class.
/// </summary>
[TestFixture]
[FixtureLifeCycle(LifeCycle.InstancePerTestCase)]
public class SubsectionRepositoryTests
{
    private readonly SubsectionRepository _subsectionRepository;

    private readonly Mock<ISubsectionDao> _subsectionDaoMock;
    private readonly Mock<IDbTransaction> _dbTransactionMock;

    /// <summary>
    /// Only constructor.
    /// </summary>
    public SubsectionRepositoryTests()
    {
        _subsectionDaoMock = new Mock<ISubsectionDao>(MockBehavior.Strict);
        _dbTransactionMock = new Mock<IDbTransaction>(MockBehavior.Strict);

        _subsectionRepository = new SubsectionRepository(_subsectionDaoMock.Object);
    }

    /// <summary>
    /// Function that is run after each test.
    /// </summary>
    [TearDown]
    public void TearDown()
    {
        _subsectionDaoMock.VerifyAll();
        _dbTransactionMock.VerifyAll();
    }

    #region GetAllAsync Tests

    /// <summary>
    /// Tests that <see cref="SubsectionRepository.GetAllAsync"/> returns the subsections from the DAO.
    /// </summary>
    [Test]
    public async Task GetAllAsync_ReturnsAllSubsections_SuccessTest()
    {
        #region Setup

        var subsections = new List<Subsection> { new Subsection(), new Subsection() };

        _subsectionDaoMock.Setup(mock => mock.GetAllAsync(_dbTransactionMock.Object))
            .ReturnsAsync(subsections)
            .Verifiable(Times.Once);

        #endregion Setup

        var result = await _subsectionRepository.GetAllAsync(_dbTransactionMock.Object);

        Assert.That(result, Is.SameAs(subsections));
    }

    /// <summary>
    /// Tests that <see cref="SubsectionRepository.GetAllAsync"/> returns an empty list when there are no subsections.
    /// </summary>
    [Test]
    public async Task GetAllAsync_ReturnsEmptyListWhenNoData_SuccessTest()
    {
        #region Setup

        var subsections = new List<Subsection>();

        _subsectionDaoMock.Setup(mock => mock.GetAllAsync(_dbTransactionMock.Object))
            .ReturnsAsync(subsections)
            .Verifiable(Times.Once);

        #endregion Setup

        var result = await _subsectionRepository.GetAllAsync(_dbTransactionMock.Object);

        Assert.That(result, Is.Empty);
    }

    #endregion GetAllAsync Tests

    #region GetByIdAsync Tests

    /// <summary>
    /// Tests that <see cref="SubsectionRepository.GetByIdAsync"/> returns the subsection from the DAO.
    /// </summary>
    [Test]
    public async Task GetByIdAsync_ReturnsSubsection_SuccessTest()
    {
        #region Setup

        var id = Guid.NewGuid();
        var subsection = new Subsection();

        _subsectionDaoMock.Setup(mock => mock.GetByIdAsync(id, _dbTransactionMock.Object))
            .ReturnsAsync(subsection)
            .Verifiable(Times.Once);

        #endregion Setup

        var result = await _subsectionRepository.GetByIdAsync(id, _dbTransactionMock.Object);

        Assert.That(result, Is.SameAs(subsection));
    }

    /// <summary>
    /// Tests that <see cref="SubsectionRepository.GetByIdAsync"/> returns null when the subsection is not found.
    /// </summary>
    [Test]
    public async Task GetByIdAsync_ReturnsNullWhenNotExists_SuccessTest()
    {
        #region Setup

        var id = Guid.NewGuid();

        _subsectionDaoMock.Setup(mock => mock.GetByIdAsync(id, _dbTransactionMock.Object))
            .ReturnsAsync((Subsection?)null)
            .Verifiable(Times.Once);

        #endregion Setup

        var result = await _subsectionRepository.GetByIdAsync(id, _dbTransactionMock.Object);

        Assert.That(result, Is.Null);
    }

    #endregion GetByIdAsync Tests

    #region CreateAsync Tests

    /// <summary>
    /// Tests that <see cref="SubsectionRepository.CreateAsync"/> returns the subsection created by the DAO.
    /// </summary>
    [Test]
    public async Task CreateAsync_ReturnsCreatedSubsection_SuccessTest()
    {
        #region Setup

        var subsection = new Subsection();
        var createdSubsection = new Subsection();

        _subsectionDaoMock.Setup(mock => mock.CreateAsync(subsection, _dbTransactionMock.Object))
            .ReturnsAsync(createdSubsection)
            .Verifiable(Times.Once);

        #endregion Setup

        var result = await _subsectionRepository.CreateAsync(subsection, _dbTransactionMock.Object);

        Assert.That(result, Is.SameAs(createdSubsection));
    }

    #endregion CreateAsync Tests

    #region UpdateAsync Tests

    /// <summary>
    /// Tests that <see cref="SubsectionRepository.UpdateAsync"/> returns true when the DAO updates the subsection.
    /// </summary>
    [Test]
    public async Task UpdateAsync_ReturnsTrueOnSuccess_SuccessTest()
    {
        #region Setup

        var subsection = new Subsection();

        _subsectionDaoMock.Setup(mock => mock.UpdateAsync(subsection, _dbTransactionMock.Object))
            .ReturnsAsync(true)
            .Verifiable(Times.Once);

        #endregion Setup

        var result = await _subsectionRepository.UpdateAsync(subsection, _dbTransactionMock.Object);

        Assert.That(result, Is.True);
    }

    /// <summary>
    /// Tests that <see cref="SubsectionRepository.UpdateAsync"/> returns false when there is no subsection to update.
    /// </summary>
    [Test]
    public async Task UpdateAsync_ReturnsFalseWhenNotExists_SuccessTest()
    {
        #region Setup

        var subsection = new Subsection();

        _subsectionDaoMock.Setup(mock => mock.UpdateAsync(subsection, _dbTransactionMock.Object))
            .ReturnsAsync(false)
            .Verifiable(Times.Once);

        #endregion Setup

        var result = await _subsectionRepository.UpdateAsync(subsection, _dbTransactionMock.Object);

        Assert.That(result, Is.False);
    }

    #endregion UpdateAsync Tests

    #region DeleteAsync Tests

    /// <summary>
    /// Tests that <see cref="SubsectionRepository.DeleteAsync"/> returns true when the DAO deletes the subsection.
    /// </summary>
    [Test]
    public async Task DeleteAsync_ReturnsTrueOnSuccess_SuccessTest()
    {
        #region Setup

        var id = Guid.NewGuid();

        _subsectionDaoMock.Setup(mock => mock.DeleteAsync(id, _dbTransactionMock.Object))
            .ReturnsAsync(true)
            .Verifiable(Times.Once);

        #endregion Setup

        var result = await _subsectionRepository.DeleteAsync(id, _dbTransactionMock.Object);

        Assert.That(result, Is.True);
    }

    /// <summary>
    /// Tests that <see cref="SubsectionRepository.DeleteAsync"/> returns false when there is no subsection to delete.
    /// </summary>
    [Test]
    public async Task DeleteAsync_ReturnsFalseWhenNotExists_SuccessTest()
    {
        #region Setup

        var id = Guid.NewGuid();

        _subsectionDaoMock.Setup(mock => mock.DeleteAsync(id, _dbTransactionMock.Object))
            .ReturnsAsync(false)
            .Verifiable(Times.Once);

        #endregion Setup

        var result = await _subsectionRepository.DeleteAsync(id, _dbTransactionMock.Object);

        Assert.That(result, Is.False);
    }

    #endregion DeleteAsync Tests

    #region GetByGardenPlotIdAndSubsectionTypeIdAsync Tests

    /// <summary>
    /// Tests that <see cref="SubsectionRepository.GetByGardenPlotIdAndSubsectionTypeIdAsync"/> returns a list containing the subsection that is found.
    /// </summary>
    [Test]
    public async Task GetByGardenPlotIdAndSubsectionTypeIdAsync_ReturnsListWithSubsection_SuccessTest()
    {
        #region Setup

        var gardenPlotId = Guid.NewGuid();
        var subsectionTypeId = 4;
        var subsection = new Subsection();

        _subsectionDaoMock.Setup(mock => mock.GetByGardenPlotIdAndSubsectionTypeIdAsync(gardenPlotId, subsectionTypeId, _dbTransactionMock.Object))
            .ReturnsAsync(subsection)
            .Verifiable(Times.Once);

        #endregion Setup

        var result = await _subsectionRepository.GetByGardenPlotIdAndSubsectionTypeIdAsync(gardenPlotId, subsectionTypeId, _dbTransactionMock.Object);

        Assert.That(result, Has.Count.EqualTo(1));
        Assert.That(result[0], Is.SameAs(subsection));
    }

    /// <summary>
    /// Tests that <see cref="SubsectionRepository.GetByGardenPlotIdAndSubsectionTypeIdAsync"/> returns an empty list when no subsection is found.
    /// </summary>
    [Test]
    public async Task GetByGardenPlotIdAndSubsectionTypeIdAsync_ReturnsEmptyListWhenNotExists_SuccessTest()
    {
        #region Setup

        var gardenPlotId = Guid.NewGuid();
        var subsectionTypeId = 4;

        _subsectionDaoMock.Setup(mock => mock.GetByGardenPlotIdAndSubsectionTypeIdAsync(gardenPlotId, subsectionTypeId, _dbTransactionMock.Object))
            .ReturnsAsync((Subsection?)null)
            .Verifiable(Times.Once);

        #endregion Setup

        var result = await _subsectionRepository.GetByGardenPlotIdAndSubsectionTypeIdAsync(gardenPlotId, subsectionTypeId, _dbTransactionMock.Object);

        Assert.That(result, Is.Empty);
    }

    #endregion GetByGardenPlotIdAndSubsectionTypeIdAsync Tests

    #region GetByGeometryAsync Tests

    /// <summary>
    /// Tests that <see cref="SubsectionRepository.GetByGeometryAsync"/> returns the subsection found for the geometry.
    /// </summary>
    [Test]
    public async Task GetByGeometryAsync_ReturnsSubsection_SuccessTest()
    {
        #region Setup

        var geometry = "POLYGON((0 0, 10 0, 10 10, 0 10, 0 0))";
        var subsection = new Subsection();

        _subsectionDaoMock.Setup(mock => mock.GetByGeometryAsync(geometry, _dbTransactionMock.Object))
            .ReturnsAsync(subsection)
            .Verifiable(Times.Once);

        #endregion Setup

        var result = await _subsectionRepository.GetByGeometryAsync(geometry, _dbTransactionMock.Object);

        Assert.That(result, Is.SameAs(subsection));
    }

    /// <summary>
    /// Tests that <see cref="SubsectionRepository.GetByGeometryAsync"/> returns null when no subsection has the geometry.
    /// </summary>
    [Test]
    public async Task GetByGeometryAsync_ReturnsNullWhenNotExists_SuccessTest()
    {
        #region Setup

        var geometry = "POLYGON((0 0, 10 0, 10 10, 0 10, 0 0))";

        _subsectionDaoMock.Setup(mock => mock.GetByGeometryAsync(geometry, _dbTransactionMock.Object))
            .ReturnsAsync((Subsection?)null)
            .Verifiable(Times.Once);

        #endregion Setup

        var result = await _subsectionRepository.GetByGeometryAsync(geometry, _dbTransactionMock.Object);

        Assert.That(result, Is.Null);
    }

    #endregion GetByGeometryAsync Tests

    #region CountByGardenPlotIdAsync Tests

    /// <summary>
    /// Tests that <see cref="SubsectionRepository.CountByGardenPlotIdAsync"/> returns the count from the DAO.
    /// </summary>
    [Test]
    public async Task CountByGardenPlotIdAsync_ReturnsCount_SuccessTest()
    {
        #region Setup

        var gardenPlotId = Guid.NewGuid();
        var count = 7;

        _subsectionDaoMock.Setup(mock => mock.CountByGardenPlotIdAsync(gardenPlotId, _dbTransactionMock.Object))
            .ReturnsAsync(count)
            .Verifiable(Times.Once);

        #endregion Setup

        var result = await _subsectionRepository.CountByGardenPlotIdAsync(gardenPlotId, _dbTransactionMock.Object);

        Assert.That(result, Is.EqualTo(count));
    }

    #endregion CountByGardenPlotIdAsync Tests
}
