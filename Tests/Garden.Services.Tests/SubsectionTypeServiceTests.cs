using Garden.DataAccess;
using Garden.Models;
using Garden.Repositories.Interfaces;
using Moq;
using System.Data;

namespace Garden.Services.Tests;

/// <summary>
/// Class containing unit tests for the <see cref="SubsectionTypeService"/> class.
/// </summary>
[TestFixture]
[FixtureLifeCycle(LifeCycle.InstancePerTestCase)]
public class SubsectionTypeServiceTests
{
    private readonly SubsectionTypeService _subsectionTypeService;

    private readonly Mock<ISubsectionTypeRepository> _subsectionTypeRepositoryMock;
    private readonly Mock<IDapperDbContext> _dapperDbContextMock;
    private readonly Mock<IDbConnection> _dbConnectionMock;
    private readonly Mock<IDbTransaction> _dbTransactionMock;

    /// <summary>
    /// Only constructor.
    /// </summary>
    public SubsectionTypeServiceTests()
    {
        _subsectionTypeRepositoryMock = new Mock<ISubsectionTypeRepository>(MockBehavior.Strict);
        _dapperDbContextMock = new Mock<IDapperDbContext>(MockBehavior.Strict);
        _dbConnectionMock = new Mock<IDbConnection>(MockBehavior.Strict);
        _dbTransactionMock = new Mock<IDbTransaction>(MockBehavior.Strict);

        // Mock the database connection and transaction creation.
        _dapperDbContextMock.Setup(mock => mock.DbConnection).Returns(_dbConnectionMock.Object);
        _dbConnectionMock.Setup(mock => mock.BeginTransaction()).Returns(_dbTransactionMock.Object)
            .Verifiable(Times.Once);
        _dbTransactionMock.Setup(mock => mock.Dispose())
            .Verifiable(Times.Once);

        _subsectionTypeService = new SubsectionTypeService(_subsectionTypeRepositoryMock.Object, _dapperDbContextMock.Object);
    }

    /// <summary>
    /// Function that is run after each test.
    /// </summary>
    [TearDown]
    public void TearDown()
    {
        _subsectionTypeRepositoryMock.VerifyAll();
        _dapperDbContextMock.VerifyAll();
        _dbConnectionMock.VerifyAll();
        _dbTransactionMock.VerifyAll();
    }

    #region GetAllAsync Tests

    /// <summary>
    /// Tests that <see cref="SubsectionTypeService.GetAllAsync"/> returns the subsection types from the repository without committing.
    /// </summary>
    [Test]
    public async Task GetAllAsync_ReturnsAllSubsectionTypes_SuccessTest()
    {
        #region Setup

        var subsectionTypes = new List<SubsectionType> { new SubsectionType(), new SubsectionType() };

        _subsectionTypeRepositoryMock.Setup(mock => mock.GetAllAsync(_dbTransactionMock.Object))
            .ReturnsAsync(subsectionTypes)
            .Verifiable(Times.Once);

        #endregion Setup

        var result = await _subsectionTypeService.GetAllAsync();

        Assert.That(result, Is.SameAs(subsectionTypes));
    }

    /// <summary>
    /// Tests that <see cref="SubsectionTypeService.GetAllAsync"/> returns an empty list when there are no subsection types.
    /// </summary>
    [Test]
    public async Task GetAllAsync_ReturnsEmptyListWhenNoData_SuccessTest()
    {
        #region Setup

        var returnedSubsectionTypes = new List<SubsectionType>();
        _subsectionTypeRepositoryMock.Setup(mock => mock.GetAllAsync(_dbTransactionMock.Object))
            .ReturnsAsync(returnedSubsectionTypes)
            .Verifiable(Times.Once);

        #endregion Setup

        var result = await _subsectionTypeService.GetAllAsync();

        Assert.That(result, Is.Empty);
    }

    #endregion GetAllAsync Tests

    #region GetByIdAsync Tests

    /// <summary>
    /// Tests that <see cref="SubsectionTypeService.GetByIdAsync"/> returns the subsection type from the repository.
    /// </summary>
    [Test]
    public async Task GetByIdAsync_ReturnsSubsectionType_SuccessTest()
    {
        #region Setup

        var id = 3;
        var subsectionType = new SubsectionType();

        _subsectionTypeRepositoryMock.Setup(mock => mock.GetByIdAsync(id, _dbTransactionMock.Object))
            .ReturnsAsync(subsectionType)
            .Verifiable(Times.Once);

        #endregion Setup

        var result = await _subsectionTypeService.GetByIdAsync(id);

        Assert.That(result, Is.SameAs(subsectionType));
    }

    /// <summary>
    /// Tests that <see cref="SubsectionTypeService.GetByIdAsync"/> returns null when the subsection type is not found.
    /// </summary>
    [Test]
    public async Task GetByIdAsync_ReturnsNullWhenNotExists_SuccessTest()
    {
        #region Setup

        var id = 99;

        _subsectionTypeRepositoryMock.Setup(mock => mock.GetByIdAsync(id, _dbTransactionMock.Object))
            .ReturnsAsync((SubsectionType?)null)
            .Verifiable(Times.Once);

        #endregion Setup

        var result = await _subsectionTypeService.GetByIdAsync(id);

        Assert.That(result, Is.Null);
    }

    #endregion GetByIdAsync Tests

    #region CreateAsync Tests

    /// <summary>
    /// Tests that <see cref="SubsectionTypeService.CreateAsync"/> commits the new subsection type and returns it.
    /// </summary>
    [Test]
    public async Task CreateAsync_CommitsAndReturnsSubsectionType_SuccessTest()
    {
        #region Setup

        var subsectionType = new SubsectionType();
        var createdSubsectionType = new SubsectionType();

        _subsectionTypeRepositoryMock.Setup(mock => mock.CreateAsync(subsectionType, _dbTransactionMock.Object))
            .ReturnsAsync(createdSubsectionType)
            .Verifiable(Times.Once);
        _dbTransactionMock.Setup(mock => mock.Commit()).Verifiable(Times.Once);

        #endregion Setup

        var result = await _subsectionTypeService.CreateAsync(subsectionType);

        Assert.That(result, Is.SameAs(createdSubsectionType));
    }

    #endregion CreateAsync Tests

    #region UpdateAsync Tests

    /// <summary>
    /// Tests that <see cref="SubsectionTypeService.UpdateAsync"/> commits the change and returns the saved subsection type.
    /// </summary>
    [Test]
    public async Task UpdateAsync_CommitsAndReturnsSubsectionType_SuccessTest()
    {
        #region Setup

        var id = 3;
        var subsectionType = new SubsectionType { Id = id };
        var updatedSubsectionType = new SubsectionType();

        _subsectionTypeRepositoryMock.Setup(mock => mock.UpdateAsync(subsectionType, _dbTransactionMock.Object))
            .ReturnsAsync(true)
            .Verifiable(Times.Once);
        _subsectionTypeRepositoryMock.Setup(mock => mock.GetByIdAsync(id, _dbTransactionMock.Object))
            .ReturnsAsync(updatedSubsectionType)
            .Verifiable(Times.Once);
        _dbTransactionMock.Setup(mock => mock.Commit()).Verifiable(Times.Once);

        #endregion Setup

        var result = await _subsectionTypeService.UpdateAsync(subsectionType);

        Assert.That(result, Is.SameAs(updatedSubsectionType));
    }

    /// <summary>
    /// Tests that <see cref="SubsectionTypeService.UpdateAsync"/> returns null without committing when the subsection type does not exist.
    /// </summary>
    [Test]
    public async Task UpdateAsync_ReturnsNullWhenNotExists_SuccessTest()
    {
        #region Setup

        var subsectionType = new SubsectionType { Id = 99 };

        _subsectionTypeRepositoryMock.Setup(mock => mock.UpdateAsync(subsectionType, _dbTransactionMock.Object))
            .ReturnsAsync(false)
            .Verifiable(Times.Once);

        #endregion Setup

        var result = await _subsectionTypeService.UpdateAsync(subsectionType);

        Assert.That(result, Is.Null);
    }

    #endregion UpdateAsync Tests

    #region DeleteAsync Tests

    /// <summary>
    /// Tests that <see cref="SubsectionTypeService.DeleteAsync"/> commits the deletion and returns true.
    /// </summary>
    [Test]
    public async Task DeleteAsync_CommitsAndReturnsTrue_SuccessTest()
    {
        #region Setup

        var id = 3;

        _subsectionTypeRepositoryMock.Setup(mock => mock.DeleteAsync(id, _dbTransactionMock.Object))
            .ReturnsAsync(true)
            .Verifiable(Times.Once);
        _dbTransactionMock.Setup(mock => mock.Commit()).Verifiable(Times.Once);

        #endregion Setup

        var result = await _subsectionTypeService.DeleteAsync(id);

        Assert.That(result, Is.True);
    }

    /// <summary>
    /// Tests that <see cref="SubsectionTypeService.DeleteAsync"/> returns false when there is no subsection type to delete.
    /// </summary>
    [Test]
    public async Task DeleteAsync_ReturnsFalseWhenNotExists_SuccessTest()
    {
        #region Setup

        var id = 99;

        _subsectionTypeRepositoryMock.Setup(mock => mock.DeleteAsync(id, _dbTransactionMock.Object))
            .ReturnsAsync(false)
            .Verifiable(Times.Once);
        _dbTransactionMock.Setup(mock => mock.Commit()).Verifiable(Times.Once);

        #endregion Setup

        var result = await _subsectionTypeService.DeleteAsync(id);

        Assert.That(result, Is.False);
    }

    #endregion DeleteAsync Tests
}
