using Garden.DataAccess.DataAccessObjects.Interfaces;
using Garden.Models;
using Moq;
using NUnit.Framework;
using System.Data;

namespace Garden.Repositories.Tests;

/// <summary>
/// Class containing unit tests for the <see cref="SubsectionTypeRepository"/> class.
/// </summary>
[TestFixture]
[FixtureLifeCycle(LifeCycle.InstancePerTestCase)]
public class SubsectionTypeRepositoryTests
{
    private readonly SubsectionTypeRepository _subsectionTypeRepository;

    private readonly Mock<ISubsectionTypeDao> _subsectionTypeDaoMock;
    private readonly Mock<IDbTransaction> _dbTransactionMock;

    /// <summary>
    /// Only constructor.
    /// </summary>
    public SubsectionTypeRepositoryTests()
    {
        _subsectionTypeDaoMock = new Mock<ISubsectionTypeDao>(MockBehavior.Strict);
        _dbTransactionMock = new Mock<IDbTransaction>(MockBehavior.Strict);

        _subsectionTypeRepository = new SubsectionTypeRepository(_subsectionTypeDaoMock.Object);
    }

    /// <summary>
    /// Function that is run after each test.
    /// </summary>
    [TearDown]
    public void TearDown()
    {
        _subsectionTypeDaoMock.VerifyAll();
        _dbTransactionMock.VerifyAll();
    }

    #region GetAllAsync Tests

    /// <summary>
    /// Tests that <see cref="SubsectionTypeRepository.GetAllAsync"/> returns the subsection types from the DAO.
    /// </summary>
    [Test]
    public async Task GetAllAsync_ReturnsAllSubsectionTypes_SuccessTest()
    {
        #region Setup

        var subsectionTypes = new List<SubsectionType> { new SubsectionType(), new SubsectionType() };

        _subsectionTypeDaoMock.Setup(mock => mock.GetAllAsync(_dbTransactionMock.Object))
            .ReturnsAsync(subsectionTypes)
            .Verifiable(Times.Once);

        #endregion Setup

        var result = await _subsectionTypeRepository.GetAllAsync(_dbTransactionMock.Object);

        Assert.That(result, Is.SameAs(subsectionTypes));
    }

    /// <summary>
    /// Tests that <see cref="SubsectionTypeRepository.GetAllAsync"/> returns an empty list when there are no subsection types.
    /// </summary>
    [Test]
    public async Task GetAllAsync_ReturnsEmptyListWhenNoData_SuccessTest()
    {
        #region Setup

        var subsectionTypes = new List<SubsectionType>();

        _subsectionTypeDaoMock.Setup(mock => mock.GetAllAsync(_dbTransactionMock.Object))
            .ReturnsAsync(subsectionTypes)
            .Verifiable(Times.Once);

        #endregion Setup

        var result = await _subsectionTypeRepository.GetAllAsync(_dbTransactionMock.Object);

        Assert.That(result, Is.Empty);
    }

    #endregion GetAllAsync Tests

    #region GetByIdAsync Tests

    /// <summary>
    /// Tests that <see cref="SubsectionTypeRepository.GetByIdAsync"/> returns the subsection type from the DAO.
    /// </summary>
    [Test]
    public async Task GetByIdAsync_ReturnsSubsectionType_SuccessTest()
    {
        #region Setup

        var id = 3;
        var subsectionType = new SubsectionType();

        _subsectionTypeDaoMock.Setup(mock => mock.GetByIdAsync(id, _dbTransactionMock.Object))
            .ReturnsAsync(subsectionType)
            .Verifiable(Times.Once);

        #endregion Setup

        var result = await _subsectionTypeRepository.GetByIdAsync(id, _dbTransactionMock.Object);

        Assert.That(result, Is.SameAs(subsectionType));
    }

    /// <summary>
    /// Tests that <see cref="SubsectionTypeRepository.GetByIdAsync"/> returns null when the subsection type is not found.
    /// </summary>
    [Test]
    public async Task GetByIdAsync_ReturnsNullWhenNotExists_SuccessTest()
    {
        #region Setup

        var id = 99;

        _subsectionTypeDaoMock.Setup(mock => mock.GetByIdAsync(id, _dbTransactionMock.Object))
            .ReturnsAsync((SubsectionType?)null)
            .Verifiable(Times.Once);

        #endregion Setup

        var result = await _subsectionTypeRepository.GetByIdAsync(id, _dbTransactionMock.Object);

        Assert.That(result, Is.Null);
    }

    #endregion GetByIdAsync Tests

    #region CreateAsync Tests

    /// <summary>
    /// Tests that <see cref="SubsectionTypeRepository.CreateAsync"/> returns the subsection type created by the DAO.
    /// </summary>
    [Test]
    public async Task CreateAsync_ReturnsCreatedSubsectionType_SuccessTest()
    {
        #region Setup

        var subsectionType = new SubsectionType();
        var createdSubsectionType = new SubsectionType();

        _subsectionTypeDaoMock.Setup(mock => mock.CreateAsync(subsectionType, _dbTransactionMock.Object))
            .ReturnsAsync(createdSubsectionType)
            .Verifiable(Times.Once);

        #endregion Setup

        var result = await _subsectionTypeRepository.CreateAsync(subsectionType, _dbTransactionMock.Object);

        Assert.That(result, Is.SameAs(createdSubsectionType));
    }

    #endregion CreateAsync Tests

    #region UpdateAsync Tests

    /// <summary>
    /// Tests that <see cref="SubsectionTypeRepository.UpdateAsync"/> returns true when the DAO updates the subsection type.
    /// </summary>
    [Test]
    public async Task UpdateAsync_ReturnsTrueOnSuccess_SuccessTest()
    {
        #region Setup

        var subsectionType = new SubsectionType();

        _subsectionTypeDaoMock.Setup(mock => mock.UpdateAsync(subsectionType, _dbTransactionMock.Object))
            .ReturnsAsync(true)
            .Verifiable(Times.Once);

        #endregion Setup

        var result = await _subsectionTypeRepository.UpdateAsync(subsectionType, _dbTransactionMock.Object);

        Assert.That(result, Is.True);
    }

    /// <summary>
    /// Tests that <see cref="SubsectionTypeRepository.UpdateAsync"/> returns false when there is no subsection type to update.
    /// </summary>
    [Test]
    public async Task UpdateAsync_ReturnsFalseWhenNotExists_SuccessTest()
    {
        #region Setup

        var subsectionType = new SubsectionType();

        _subsectionTypeDaoMock.Setup(mock => mock.UpdateAsync(subsectionType, _dbTransactionMock.Object))
            .ReturnsAsync(false)
            .Verifiable(Times.Once);

        #endregion Setup

        var result = await _subsectionTypeRepository.UpdateAsync(subsectionType, _dbTransactionMock.Object);

        Assert.That(result, Is.False);
    }

    #endregion UpdateAsync Tests

    #region DeleteAsync Tests

    /// <summary>
    /// Tests that <see cref="SubsectionTypeRepository.DeleteAsync"/> returns true when the DAO deletes the subsection type.
    /// </summary>
    [Test]
    public async Task DeleteAsync_ReturnsTrueOnSuccess_SuccessTest()
    {
        #region Setup

        var id = 3;

        _subsectionTypeDaoMock.Setup(mock => mock.DeleteAsync(id, _dbTransactionMock.Object))
            .ReturnsAsync(true)
            .Verifiable(Times.Once);

        #endregion Setup

        var result = await _subsectionTypeRepository.DeleteAsync(id, _dbTransactionMock.Object);

        Assert.That(result, Is.True);
    }

    /// <summary>
    /// Tests that <see cref="SubsectionTypeRepository.DeleteAsync"/> returns false when there is no subsection type to delete.
    /// </summary>
    [Test]
    public async Task DeleteAsync_ReturnsFalseWhenNotExists_SuccessTest()
    {
        #region Setup

        var id = 99;

        _subsectionTypeDaoMock.Setup(mock => mock.DeleteAsync(id, _dbTransactionMock.Object))
            .ReturnsAsync(false)
            .Verifiable(Times.Once);

        #endregion Setup

        var result = await _subsectionTypeRepository.DeleteAsync(id, _dbTransactionMock.Object);

        Assert.That(result, Is.False);
    }

    #endregion DeleteAsync Tests
}
