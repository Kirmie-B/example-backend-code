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
/// Class containing unit tests for the <see cref="GardenPlotController"/> class.
/// </summary>
[TestFixture]
[FixtureLifeCycle(LifeCycle.InstancePerTestCase)]
public class GardenPlotControllerTests
{
    private readonly GardenPlotController _gardenPlotController;

    private readonly Mock<IGardenPlotService> _gardenPlotServiceMock;

    /// <summary>
    /// Only constructor.
    /// </summary>
    public GardenPlotControllerTests()
    {
        _gardenPlotServiceMock = new Mock<IGardenPlotService>(MockBehavior.Strict);

        _gardenPlotController = new GardenPlotController(_gardenPlotServiceMock.Object);
    }

    /// <summary>
    /// Function that is run after each test.
    /// </summary>
    [TearDown]
    public void TearDown()
    {
        _gardenPlotServiceMock.VerifyAll();
    }

    #region GetAllAsync Tests

    /// <summary>
    /// Tests that <see cref="GardenPlotController.GetAllAsync"/> returns a 200 result containing every garden plot.
    /// </summary>
    [Test]
    public async Task GetAllAsync_ReturnsOK_SuccessTest()
    {
        #region Setup

        var id1 = Guid.NewGuid();
        var name1 = "Backyard";
        var id2 = Guid.NewGuid();
        var name2 = "Front Yard";

        var gardenPlots = new List<GardenPlot>
        {
            new GardenPlot { Id = id1, Name = name1 },
            new GardenPlot { Id = id2, Name = name2 },
        };

        _gardenPlotServiceMock.Setup(mock => mock.GetAllAsync())
            .ReturnsAsync(gardenPlots)
            .Verifiable(Times.Once);

        #endregion Setup

        var result = await _gardenPlotController.GetAllAsync();

        Assert.That(result.Result, Is.TypeOf<OkObjectResult>());

        var gardenPlotResults = ((OkObjectResult)result.Result).Value as List<GardenPlotResponseDto>;
        Assert.That(gardenPlotResults, Is.Not.Null);
        Assert.That(gardenPlotResults, Has.Count.EqualTo(2));

        Assert.Multiple(() =>
        {
            Assert.That(gardenPlotResults[0].Id, Is.EqualTo(id1));
            Assert.That(gardenPlotResults[0].Name, Is.EqualTo(name1));
            Assert.That(gardenPlotResults[1].Id, Is.EqualTo(id2));
            Assert.That(gardenPlotResults[1].Name, Is.EqualTo(name2));
        });
    }

    /// <summary>
    /// Tests that <see cref="GardenPlotController.GetAllAsync"/> returns a 200 result with an empty list when there are no garden plots.
    /// </summary>
    [Test]
    public async Task GetAllAsync_ReturnsOK_WhenNoDataFound_SuccessTest()
    {
        #region Setup

        var returnedGardenPlots = new List<GardenPlot>();
        _gardenPlotServiceMock.Setup(mock => mock.GetAllAsync())
            .ReturnsAsync(returnedGardenPlots)
            .Verifiable(Times.Once);

        #endregion Setup

        var result = await _gardenPlotController.GetAllAsync();

        Assert.That(result.Result, Is.TypeOf<OkObjectResult>());
        Assert.That(((OkObjectResult)result.Result).Value, Is.Empty);
    }

    #endregion GetAllAsync Tests

    #region GetByIdAsync Tests

    /// <summary>
    /// Tests that <see cref="GardenPlotController.GetByIdAsync"/> returns a 200 result containing the garden plot.
    /// </summary>
    [Test]
    public async Task GetByIdAsync_ReturnsOK_SuccessTest()
    {
        #region Setup

        var id = Guid.NewGuid();
        var name = "Backyard";

        var returnedGardenPlot = new GardenPlot { Id = id, Name = name };
        _gardenPlotServiceMock.Setup(mock => mock.GetByIdAsync(id))
            .ReturnsAsync(returnedGardenPlot)
            .Verifiable(Times.Once);

        #endregion Setup

        var result = await _gardenPlotController.GetByIdAsync(id);

        Assert.That(result.Result, Is.TypeOf<OkObjectResult>());

        var gardenPlotResult = ((OkObjectResult)result.Result).Value as GardenPlotResponseDto;
        Assert.That(gardenPlotResult, Is.Not.Null);

        Assert.Multiple(() =>
        {
            Assert.That(gardenPlotResult.Id, Is.EqualTo(id));
            Assert.That(gardenPlotResult.Name, Is.EqualTo(name));
        });
    }

    /// <summary>
    /// Tests that <see cref="GardenPlotController.GetByIdAsync"/> returns a 404 result when the garden plot is not found.
    /// </summary>
    [Test]
    public async Task GetByIdAsync_ReturnsNotFound_SuccessTest()
    {
        #region Setup

        var id = Guid.NewGuid();

        _gardenPlotServiceMock.Setup(mock => mock.GetByIdAsync(id))
            .ReturnsAsync((GardenPlot?)null)
            .Verifiable(Times.Once);

        #endregion Setup

        var result = await _gardenPlotController.GetByIdAsync(id);

        Assert.That(result.Result, Is.TypeOf<NotFoundResult>());
    }

    #endregion GetByIdAsync Tests

    #region CreateAsync Tests

    /// <summary>
    /// Tests that <see cref="GardenPlotController.CreateAsync"/> returns a 201 result that points at the get by ID endpoint.
    /// </summary>
    [Test]
    public async Task CreateAsync_ReturnsCreated_SuccessTest()
    {
        #region Setup

        var id = Guid.NewGuid();
        var name = "Backyard";
        var notes = "Test notes";
        var requestDto = new GardenPlotRequestDto { Name = name, Notes = notes };

        var returnedGardenPlot = new GardenPlot { Id = id, Name = name, Notes = notes };
        _gardenPlotServiceMock.Setup(mock => mock.CreateAsync(It.Is<GardenPlot>(gardenPlot =>
                gardenPlot.Id == Guid.Empty && gardenPlot.Name == name && gardenPlot.Notes == notes)))
            .ReturnsAsync(returnedGardenPlot)
            .Verifiable(Times.Once);

        #endregion Setup

        var result = await _gardenPlotController.CreateAsync(requestDto);

        Assert.That(result.Result, Is.TypeOf<CreatedAtActionResult>());

        var createdResult = (CreatedAtActionResult)result.Result;
        var gardenPlotResult = createdResult.Value as GardenPlotResponseDto;
        Assert.That(gardenPlotResult, Is.Not.Null);

        // The framework finds the endpoint by its action name, which must match the name in the response.
        var getByIdMethod = typeof(GardenPlotController).GetMethod(nameof(GardenPlotController.GetByIdAsync));
        var actionName = getByIdMethod!.GetCustomAttribute<ActionNameAttribute>()?.Name;

        Assert.Multiple(() =>
        {
            Assert.That(createdResult.StatusCode, Is.EqualTo(StatusCodes.Status201Created));
            Assert.That(createdResult.ActionName, Is.EqualTo(actionName));
            Assert.That(createdResult.RouteValues!["id"], Is.EqualTo(id));
            Assert.That(gardenPlotResult.Id, Is.EqualTo(id));
            Assert.That(gardenPlotResult.Name, Is.EqualTo(name));
            Assert.That(gardenPlotResult.Notes, Is.EqualTo(notes));
        });
    }

    #endregion CreateAsync Tests

    #region UpdateAsync Tests

    /// <summary>
    /// Tests that <see cref="GardenPlotController.UpdateAsync"/> updates the garden plot from the route ID and returns a 200 result.
    /// </summary>
    [Test]
    public async Task UpdateAsync_ReturnsOK_SuccessTest()
    {
        #region Setup

        var id = Guid.NewGuid();
        var name = "Updated Backyard";
        var requestDto = new GardenPlotRequestDto { Name = name };

        var returnedGardenPlot = new GardenPlot { Id = id, Name = name };
        _gardenPlotServiceMock.Setup(mock => mock.UpdateAsync(It.Is<GardenPlot>(gardenPlot => gardenPlot.Id == id && gardenPlot.Name == name)))
            .ReturnsAsync(returnedGardenPlot)
            .Verifiable(Times.Once);

        #endregion Setup

        var result = await _gardenPlotController.UpdateAsync(id, requestDto);

        Assert.That(result.Result, Is.TypeOf<OkObjectResult>());

        var gardenPlotResult = ((OkObjectResult)result.Result).Value as GardenPlotResponseDto;
        Assert.That(gardenPlotResult, Is.Not.Null);

        Assert.Multiple(() =>
        {
            Assert.That(gardenPlotResult.Id, Is.EqualTo(id));
            Assert.That(gardenPlotResult.Name, Is.EqualTo(name));
        });
    }

    /// <summary>
    /// Tests that <see cref="GardenPlotController.UpdateAsync"/> returns a 404 result when the garden plot does not exist.
    /// </summary>
    [Test]
    public async Task UpdateAsync_ReturnsNotFound_SuccessTest()
    {
        #region Setup

        var id = Guid.NewGuid();
        var name = "Missing";
        var requestDto = new GardenPlotRequestDto { Name = name };

        _gardenPlotServiceMock.Setup(mock => mock.UpdateAsync(It.Is<GardenPlot>(gardenPlot => gardenPlot.Id == id && gardenPlot.Name == name)))
            .ReturnsAsync((GardenPlot?)null)
            .Verifiable(Times.Once);

        #endregion Setup

        var result = await _gardenPlotController.UpdateAsync(id, requestDto);

        Assert.That(result.Result, Is.TypeOf<NotFoundResult>());
    }

    #endregion UpdateAsync Tests

    #region DeleteAsync Tests

    /// <summary>
    /// Tests that <see cref="GardenPlotController.DeleteAsync"/> returns a 204 result when the garden plot is deleted.
    /// </summary>
    [Test]
    public async Task DeleteAsync_ReturnsNoContent_SuccessTest()
    {
        #region Setup

        var id = Guid.NewGuid();

        _gardenPlotServiceMock.Setup(mock => mock.DeleteAsync(id))
            .ReturnsAsync(true)
            .Verifiable(Times.Once);

        #endregion Setup

        var result = await _gardenPlotController.DeleteAsync(id);

        Assert.That(result, Is.TypeOf<NoContentResult>());
    }

    /// <summary>
    /// Tests that <see cref="GardenPlotController.DeleteAsync"/> returns a 404 result when there is no garden plot to delete.
    /// </summary>
    [Test]
    public async Task DeleteAsync_ReturnsNotFound_SuccessTest()
    {
        #region Setup

        var id = Guid.NewGuid();

        _gardenPlotServiceMock.Setup(mock => mock.DeleteAsync(id))
            .ReturnsAsync(false)
            .Verifiable(Times.Once);

        #endregion Setup

        var result = await _gardenPlotController.DeleteAsync(id);

        Assert.That(result, Is.TypeOf<NotFoundResult>());
    }

    #endregion DeleteAsync Tests
}
