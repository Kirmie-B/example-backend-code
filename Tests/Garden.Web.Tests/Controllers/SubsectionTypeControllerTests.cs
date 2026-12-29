using Garden.DataTransferObjects;
using Garden.Models;
using Garden.Services.Interfaces;
using Garden.Web.Controllers;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Moq;
using System.Reflection;

namespace Garden.Web.Tests.Controllers;

/// <summary>
/// Class containing unit tests for the <see cref="SubsectionTypeController"/> class.
/// </summary>
[TestFixture]
[FixtureLifeCycle(LifeCycle.InstancePerTestCase)]
public class SubsectionTypeControllerTests
{
    private readonly SubsectionTypeController _subsectionTypeController;

    private readonly Mock<ISubsectionTypeService> _subsectionTypeServiceMock;

    /// <summary>
    /// Only constructor.
    /// </summary>
    public SubsectionTypeControllerTests()
    {
        _subsectionTypeServiceMock = new Mock<ISubsectionTypeService>(MockBehavior.Strict);

        _subsectionTypeController = new SubsectionTypeController(_subsectionTypeServiceMock.Object);
    }

    /// <summary>
    /// Function that is run after each test.
    /// </summary>
    [TearDown]
    public void TearDown()
    {
        _subsectionTypeServiceMock.VerifyAll();
    }

    #region GetAllAsync Tests

    /// <summary>
    /// Tests that <see cref="SubsectionTypeController.GetAllAsync"/> returns a 200 result containing every subsection type.
    /// </summary>
    [Test]
    public async Task GetAllAsync_ReturnsOK_SuccessTest()
    {
        #region Setup

        var id1 = 1;
        var name1 = "Walkway";
        var description1 = "Walkway areas";
        var id2 = 2;
        var name2 = "Grass";
        var description2 = "Grass areas";

        var subsectionTypes = new List<SubsectionType>
        {
            new SubsectionType { Id = id1, Name = name1, Description = description1 },
            new SubsectionType { Id = id2, Name = name2, Description = description2 },
        };

        _subsectionTypeServiceMock.Setup(mock => mock.GetAllAsync())
            .ReturnsAsync(subsectionTypes)
            .Verifiable(Times.Once);

        #endregion Setup

        var result = await _subsectionTypeController.GetAllAsync();

        Assert.That(result.Result, Is.TypeOf<OkObjectResult>());

        var subsectionTypeResults = ((OkObjectResult)result.Result).Value as List<SubsectionTypeResponseDto>;
        Assert.That(subsectionTypeResults, Is.Not.Null);
        Assert.That(subsectionTypeResults, Has.Count.EqualTo(2));

        Assert.Multiple(() =>
        {
            Assert.That(subsectionTypeResults[0].Id, Is.EqualTo(id1));
            Assert.That(subsectionTypeResults[0].Name, Is.EqualTo(name1));
            Assert.That(subsectionTypeResults[0].Description, Is.EqualTo(description1));
            Assert.That(subsectionTypeResults[1].Id, Is.EqualTo(id2));
            Assert.That(subsectionTypeResults[1].Name, Is.EqualTo(name2));
            Assert.That(subsectionTypeResults[1].Description, Is.EqualTo(description2));
        });
    }

    /// <summary>
    /// Tests that <see cref="SubsectionTypeController.GetAllAsync"/> returns a 200 result with an empty list when there are no subsection types.
    /// </summary>
    [Test]
    public async Task GetAllAsync_ReturnsOK_WhenNoDataFound_SuccessTest()
    {
        #region Setup

        var returnedSubsectionTypes = new List<SubsectionType>();
        _subsectionTypeServiceMock.Setup(mock => mock.GetAllAsync())
            .ReturnsAsync(returnedSubsectionTypes)
            .Verifiable(Times.Once);

        #endregion Setup

        var result = await _subsectionTypeController.GetAllAsync();

        Assert.That(result.Result, Is.TypeOf<OkObjectResult>());

        Assert.That(((OkObjectResult)result.Result).Value, Is.Empty);
    }

    #endregion GetAllAsync Tests

    #region GetByIdAsync Tests

    /// <summary>
    /// Tests that <see cref="SubsectionTypeController.GetByIdAsync"/> returns a 200 result containing the subsection type.
    /// </summary>
    [Test]
    public async Task GetByIdAsync_ReturnsOK_SuccessTest()
    {
        #region Setup

        var id = 3;
        var name = "Walkway";
        var description = "Walkway areas";

        var returnedSubsectionType = new SubsectionType { Id = id, Name = name, Description = description };
        _subsectionTypeServiceMock.Setup(mock => mock.GetByIdAsync(id))
            .ReturnsAsync(returnedSubsectionType)
            .Verifiable(Times.Once);

        #endregion Setup

        var result = await _subsectionTypeController.GetByIdAsync(id);

        Assert.That(result.Result, Is.TypeOf<OkObjectResult>());

        var subsectionTypeResult = ((OkObjectResult)result.Result).Value as SubsectionTypeResponseDto;
        Assert.That(subsectionTypeResult, Is.Not.Null);

        Assert.Multiple(() =>
        {
            Assert.That(subsectionTypeResult.Id, Is.EqualTo(id));
            Assert.That(subsectionTypeResult.Name, Is.EqualTo(name));
            Assert.That(subsectionTypeResult.Description, Is.EqualTo(description));
        });
    }

    /// <summary>
    /// Tests that <see cref="SubsectionTypeController.GetByIdAsync"/> returns a 404 result when the subsection type is not found.
    /// </summary>
    [Test]
    public async Task GetByIdAsync_ReturnsNotFound_SuccessTest()
    {
        #region Setup

        var id = 99;

        _subsectionTypeServiceMock.Setup(mock => mock.GetByIdAsync(id))
            .ReturnsAsync((SubsectionType?)null)
            .Verifiable(Times.Once);

        #endregion Setup

        var result = await _subsectionTypeController.GetByIdAsync(id);

        Assert.That(result.Result, Is.TypeOf<NotFoundResult>());
    }

    #endregion GetByIdAsync Tests

    #region CreateAsync Tests

    /// <summary>
    /// Tests that <see cref="SubsectionTypeController.CreateAsync"/> returns a 201 result that points at the get by ID endpoint.
    /// </summary>
    [Test]
    public async Task CreateAsync_ReturnsCreated_SuccessTest()
    {
        #region Setup

        var id = 3;
        var name = "Walkway";
        var description = "Walkway areas";
        var requestDto = new SubsectionTypeRequestDto { Name = name, Description = description };

        var returnedSubsectionType = new SubsectionType { Id = id, Name = name, Description = description };
        _subsectionTypeServiceMock.Setup(mock => mock.CreateAsync(It.Is<SubsectionType>(subsectionType =>
                subsectionType.Id == 0 && subsectionType.Name == name && subsectionType.Description == description)))
            .ReturnsAsync(returnedSubsectionType)
            .Verifiable(Times.Once);

        #endregion Setup

        var result = await _subsectionTypeController.CreateAsync(requestDto);

        Assert.That(result.Result, Is.TypeOf<CreatedAtActionResult>());

        var createdResult = (CreatedAtActionResult)result.Result;

        // The framework finds the endpoint by its action name, which must match the name in the response.
        var getByIdMethod = typeof(SubsectionTypeController).GetMethod(nameof(SubsectionTypeController.GetByIdAsync));
        var actionName = getByIdMethod!.GetCustomAttribute<ActionNameAttribute>()?.Name;

        var subsectionTypeResult = createdResult.Value as SubsectionTypeResponseDto;
        Assert.That(subsectionTypeResult, Is.Not.Null);

        Assert.Multiple(() =>
        {
            Assert.That(createdResult.StatusCode, Is.EqualTo(StatusCodes.Status201Created));
            Assert.That(createdResult.ActionName, Is.EqualTo(actionName));
            Assert.That(createdResult.RouteValues!["id"], Is.EqualTo(id));
            Assert.That(subsectionTypeResult.Id, Is.EqualTo(id));
            Assert.That(subsectionTypeResult.Name, Is.EqualTo(name));
            Assert.That(subsectionTypeResult.Description, Is.EqualTo(description));
        });
    }

    #endregion CreateAsync Tests

    #region UpdateAsync Tests

    /// <summary>
    /// Tests that <see cref="SubsectionTypeController.UpdateAsync"/> updates the subsection type from the route ID and returns a 200 result.
    /// </summary>
    [Test]
    public async Task UpdateAsync_ReturnsOK_SuccessTest()
    {
        #region Setup

        var id = 3;
        var name = "Walkway";
        var description = "Walkway areas";
        var requestDto = new SubsectionTypeRequestDto { Name = name, Description = description };

        var returnedSubsectionType = new SubsectionType { Id = id, Name = name, Description = description };
        _subsectionTypeServiceMock.Setup(mock => mock.UpdateAsync(It.Is<SubsectionType>(subsectionType =>
                subsectionType.Id == id && subsectionType.Name == name && subsectionType.Description == description)))
            .ReturnsAsync(returnedSubsectionType)
            .Verifiable(Times.Once);

        #endregion Setup

        var result = await _subsectionTypeController.UpdateAsync(id, requestDto);

        Assert.That(result.Result, Is.TypeOf<OkObjectResult>());

        var subsectionTypeResult = ((OkObjectResult)result.Result).Value as SubsectionTypeResponseDto;
        Assert.That(subsectionTypeResult, Is.Not.Null);

        Assert.Multiple(() =>
        {
            Assert.That(subsectionTypeResult.Id, Is.EqualTo(id));
            Assert.That(subsectionTypeResult.Name, Is.EqualTo(name));
            Assert.That(subsectionTypeResult.Description, Is.EqualTo(description));
        });
    }

    /// <summary>
    /// Tests that <see cref="SubsectionTypeController.UpdateAsync"/> returns a 404 result when the subsection type does not exist.
    /// </summary>
    [Test]
    public async Task UpdateAsync_ReturnsNotFound_SuccessTest()
    {
        #region Setup

        var id = 99;
        var name = "Walkway";
        var description = "Walkway areas";
        var requestDto = new SubsectionTypeRequestDto { Name = name, Description = description };

        _subsectionTypeServiceMock.Setup(mock => mock.UpdateAsync(It.Is<SubsectionType>(subsectionType =>
                subsectionType.Id == id && subsectionType.Name == name && subsectionType.Description == description)))
            .ReturnsAsync((SubsectionType?)null)
            .Verifiable(Times.Once);

        #endregion Setup

        var result = await _subsectionTypeController.UpdateAsync(id, requestDto);

        Assert.That(result.Result, Is.TypeOf<NotFoundResult>());
    }

    #endregion UpdateAsync Tests

    #region DeleteAsync Tests

    /// <summary>
    /// Tests that <see cref="SubsectionTypeController.DeleteAsync"/> returns a 204 result when the subsection type is deleted.
    /// </summary>
    [Test]
    public async Task DeleteAsync_ReturnsNoContent_SuccessTest()
    {
        #region Setup

        var id = 3;

        _subsectionTypeServiceMock.Setup(mock => mock.DeleteAsync(id))
            .ReturnsAsync(true)
            .Verifiable(Times.Once);

        #endregion Setup

        var result = await _subsectionTypeController.DeleteAsync(id);

        Assert.That(result, Is.TypeOf<NoContentResult>());
    }

    /// <summary>
    /// Tests that <see cref="SubsectionTypeController.DeleteAsync"/> returns a 404 result when there is no subsection type to delete.
    /// </summary>
    [Test]
    public async Task DeleteAsync_ReturnsNotFound_SuccessTest()
    {
        #region Setup

        var id = 99;

        _subsectionTypeServiceMock.Setup(mock => mock.DeleteAsync(id))
            .ReturnsAsync(false)
            .Verifiable(Times.Once);

        #endregion Setup

        var result = await _subsectionTypeController.DeleteAsync(id);

        Assert.That(result, Is.TypeOf<NotFoundResult>());
    }

    #endregion DeleteAsync Tests
}
