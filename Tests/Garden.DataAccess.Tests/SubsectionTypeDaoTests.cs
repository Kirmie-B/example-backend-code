using Garden.DataAccess.DataAccessObjects;
using Garden.Models;
using Moq;
using System.Data;

namespace Garden.DataAccess.Tests;

/// <summary>
/// Class containing unit tests for the <see cref="SubsectionTypeDao"/> class.
/// </summary>
[TestFixture]
[FixtureLifeCycle(LifeCycle.InstancePerTestCase)]
public class SubsectionTypeDaoTests
{
    private const string _selectQuery = $@"
            SELECT 
                id AS {nameof(SubsectionType.Id)},
                name AS {nameof(SubsectionType.Name)},
                description AS {nameof(SubsectionType.Description)},
                created AS {nameof(SubsectionType.Created)},
                updated AS {nameof(SubsectionType.Updated)}
            FROM subsection_type";

    private const string _selectByIdQuery = $@"{_selectQuery}
            WHERE id = @Id";

    private const string _insertQuery = $@"
            INSERT INTO subsection_type (name, description) 
            VALUES (@Name, @Description)
            RETURNING
                id AS {nameof(SubsectionType.Id)},
                name AS {nameof(SubsectionType.Name)},
                description AS {nameof(SubsectionType.Description)},
                created AS {nameof(SubsectionType.Created)},
                updated AS {nameof(SubsectionType.Updated)}";

    private const string _updateQuery = @"
            UPDATE subsection_type 
            SET name = @Name, description = @Description, updated = NOW()
            WHERE id = @Id";

    private const string _deleteQuery = @"
            DELETE FROM subsection_type 
            WHERE id = @Id";

    private readonly SubsectionTypeDao _subsectionTypeDao;

    private readonly Mock<IDapperWrapper> _dapperWrapperMock;
    private readonly Mock<IDbTransaction> _dbTransactionMock;
    private readonly Mock<IDbConnection> _dbConnectionMock;

    /// <summary>
    /// Only constructor.
    /// </summary>
    public SubsectionTypeDaoTests()
    {
        _dapperWrapperMock = new Mock<IDapperWrapper>(MockBehavior.Strict);
        _dbTransactionMock = new Mock<IDbTransaction>(MockBehavior.Strict);
        _dbConnectionMock = new Mock<IDbConnection>(MockBehavior.Strict);

        _dbTransactionMock.Setup(mock => mock.Connection).Returns(_dbConnectionMock.Object);

        _subsectionTypeDao = new SubsectionTypeDao(_dapperWrapperMock.Object);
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
    /// Tests that <see cref="SubsectionTypeDao.GetAllAsync"/> returns an empty list when no subsection types exist.
    /// </summary>
    [Test]
    public async Task GetAllAsync_ReturnsEmptyListWhenNoData_SuccessTest()
    {
        #region Setup

        var returnedSubsectionTypes = new List<SubsectionType>();
        _dapperWrapperMock.Setup(mock => mock.QueryAsync<SubsectionType>(_dbConnectionMock.Object, _selectQuery))
            .ReturnsAsync(returnedSubsectionTypes)
            .Verifiable(Times.Once);

        #endregion Setup

        var result = await _subsectionTypeDao.GetAllAsync(_dbTransactionMock.Object);

        Assert.That(result, Is.Empty);
    }

    /// <summary>
    /// Tests that <see cref="SubsectionTypeDao.GetAllAsync"/> returns all subsection types when multiple values are returned.
    /// </summary>
    [Test]
    public async Task GetAllAsync_ReturnsAllSubsectionTypes_SuccessTest()
    {
        #region Setup

        var id1 = 1;
        var name1 = "Walkway";
        var id2 = 2;
        var name2 = "Grass";

        var subsectionTypes = new List<SubsectionType>
        {
            new SubsectionType { Id = id1, Name = name1, Description = "Designated walkway areas" },
            new SubsectionType { Id = id2, Name = name2, Description = "Grass lawn areas" },
        };

        _dapperWrapperMock.Setup(mock => mock.QueryAsync<SubsectionType>(_dbConnectionMock.Object, _selectQuery))
            .ReturnsAsync(subsectionTypes)
            .Verifiable(Times.Once);

        #endregion Setup

        var result = await _subsectionTypeDao.GetAllAsync(_dbTransactionMock.Object);

        Assert.That(result.Count, Is.EqualTo(2));

        Assert.Multiple(() =>
        {
            Assert.That(result[0].Id, Is.EqualTo(id1));
            Assert.That(result[0].Name, Is.EqualTo(name1));
            Assert.That(result[1].Id, Is.EqualTo(id2));
            Assert.That(result[1].Name, Is.EqualTo(name2));
        });
    }

    #endregion GetAllAsync Tests

    #region GetByIdAsync Tests

    /// <summary>
    /// Tests that <see cref="SubsectionTypeDao.GetByIdAsync"/> returns null when the subsection type is not found.
    /// </summary>
    [Test]
    public async Task GetByIdAsync_ReturnsNullWhenNotExists_SuccessTest()
    {
        #region Setup

        var id = 99;

        var expectedParameters = new { Id = id };
        _dapperWrapperMock.Setup(mock => mock.QueryFirstOrDefaultAsync<SubsectionType>(_dbConnectionMock.Object, _selectByIdQuery,
                DapperParameters.Matching(expectedParameters)))
            .ReturnsAsync((SubsectionType?)null)
            .Verifiable(Times.Once);

        #endregion Setup

        var result = await _subsectionTypeDao.GetByIdAsync(id, _dbTransactionMock.Object);

        Assert.That(result, Is.Null);
    }

    /// <summary>
    /// Tests that <see cref="SubsectionTypeDao.GetByIdAsync"/> returns the subsection type when found.
    /// </summary>
    [Test]
    public async Task GetByIdAsync_ReturnsSubsectionType_SuccessTest()
    {
        #region Setup

        var id = 1;
        var name = "Walkway";
        var description = "Designated walkway areas";

        var expectedParameters = new { Id = id };
        var returnedSubsectionType = new SubsectionType { Id = id, Name = name, Description = description };
        _dapperWrapperMock.Setup(mock => mock.QueryFirstOrDefaultAsync<SubsectionType>(_dbConnectionMock.Object, _selectByIdQuery,
                DapperParameters.Matching(expectedParameters)))
            .ReturnsAsync(returnedSubsectionType)
            .Verifiable(Times.Once);

        #endregion Setup

        var result = await _subsectionTypeDao.GetByIdAsync(id, _dbTransactionMock.Object);

        Assert.That(result, Is.Not.Null);

        Assert.Multiple(() =>
        {
            Assert.That(result.Id, Is.EqualTo(id));
            Assert.That(result.Name, Is.EqualTo(name));
            Assert.That(result.Description, Is.EqualTo(description));
        });
    }

    #endregion GetByIdAsync Tests

    #region CreateAsync Tests

    /// <summary>
    /// Tests that <see cref="SubsectionTypeDao.CreateAsync"/> returns the ID generated by the database and never sends one.
    /// </summary>
    [Test]
    public async Task CreateAsync_ReturnsDatabaseGeneratedId_SuccessTest()
    {
        #region Setup

        var id = 12;
        var name = "Garden";
        var description = "Main garden area";
        var subsectionType = new SubsectionType { Name = name, Description = description };

        var expectedParameters = new { Name = name, Description = description };
        var returnedSubsectionType = new SubsectionType { Id = id, Name = name, Description = description };
        _dapperWrapperMock.Setup(mock => mock.QueryFirstOrDefaultAsync<SubsectionType>(_dbConnectionMock.Object, _insertQuery,
                DapperParameters.Matching(expectedParameters)))
            .ReturnsAsync(returnedSubsectionType)
            .Verifiable(Times.Once);

        #endregion Setup

        var result = await _subsectionTypeDao.CreateAsync(subsectionType, _dbTransactionMock.Object);

        Assert.That(result, Is.Not.Null);

        Assert.Multiple(() =>
        {
            Assert.That(result.Id, Is.EqualTo(id));
            Assert.That(result.Name, Is.EqualTo(name));
            Assert.That(result.Description, Is.EqualTo(description));
        });
    }

    #endregion CreateAsync Tests

    #region UpdateAsync Tests

    /// <summary>
    /// Tests that <see cref="SubsectionTypeDao.UpdateAsync"/> returns false when there is no subsection type to update.
    /// </summary>
    [Test]
    public async Task UpdateAsync_ReturnsFalseWhenNotExists_SuccessTest()
    {
        #region Setup

        var id = 99;
        var name = "Walkway";
        var description = "";
        var subsectionType = new SubsectionType { Id = id, Name = name, Description = description };

        var expectedParameters = new
        {
            Id = id,
            Name = name,
            Description = description
        };
        _dapperWrapperMock.Setup(mock => mock.ExecuteAsync(_dbConnectionMock.Object, _updateQuery,
                DapperParameters.Matching(expectedParameters)))
            .ReturnsAsync(0)
            .Verifiable(Times.Once);

        #endregion Setup

        var result = await _subsectionTypeDao.UpdateAsync(subsectionType, _dbTransactionMock.Object);

        Assert.That(result, Is.False);
    }

    /// <summary>
    /// Tests that <see cref="SubsectionTypeDao.UpdateAsync"/> returns true when the subsection type is updated.
    /// </summary>
    [Test]
    public async Task UpdateAsync_ReturnsTrueOnSuccess_SuccessTest()
    {
        #region Setup

        var id = 1;
        var name = "Walkway";
        var description = "Updated description";
        var subsectionType = new SubsectionType { Id = id, Name = name, Description = description };

        var expectedParameters = new
        {
            Id = id,
            Name = name,
            Description = description
        };
        _dapperWrapperMock.Setup(mock => mock.ExecuteAsync(_dbConnectionMock.Object, _updateQuery,
                DapperParameters.Matching(expectedParameters)))
            .ReturnsAsync(1)
            .Verifiable(Times.Once);

        #endregion Setup

        var result = await _subsectionTypeDao.UpdateAsync(subsectionType, _dbTransactionMock.Object);

        Assert.That(result, Is.True);
    }

    #endregion UpdateAsync Tests

    #region DeleteAsync Tests

    /// <summary>
    /// Tests that <see cref="SubsectionTypeDao.DeleteAsync"/> returns false when there is no subsection type to delete.
    /// </summary>
    [Test]
    public async Task DeleteAsync_ReturnsFalseWhenNotExists_SuccessTest()
    {
        #region Setup

        var id = 99;

        var expectedParameters = new { Id = id };
        _dapperWrapperMock.Setup(mock => mock.ExecuteAsync(_dbConnectionMock.Object, _deleteQuery, DapperParameters.Matching(expectedParameters)))
            .ReturnsAsync(0)
            .Verifiable(Times.Once);

        #endregion Setup

        var result = await _subsectionTypeDao.DeleteAsync(id, _dbTransactionMock.Object);

        Assert.That(result, Is.False);
    }

    /// <summary>
    /// Tests that <see cref="SubsectionTypeDao.DeleteAsync"/> returns true when the subsection type is deleted.
    /// </summary>
    [Test]
    public async Task DeleteAsync_ReturnsTrueOnSuccess_SuccessTest()
    {
        #region Setup

        var id = 1;

        var expectedParameters = new { Id = id };
        _dapperWrapperMock.Setup(mock => mock.ExecuteAsync(_dbConnectionMock.Object, _deleteQuery, DapperParameters.Matching(expectedParameters)))
            .ReturnsAsync(1)
            .Verifiable(Times.Once);

        #endregion Setup

        var result = await _subsectionTypeDao.DeleteAsync(id, _dbTransactionMock.Object);

        Assert.That(result, Is.True);
    }

    #endregion DeleteAsync Tests
}
