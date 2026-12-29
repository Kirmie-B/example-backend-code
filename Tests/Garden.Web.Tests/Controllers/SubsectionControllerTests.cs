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
/// Class containing unit tests for the <see cref="SubsectionController"/> class.
/// </summary>
[TestFixture]
[FixtureLifeCycle(LifeCycle.InstancePerTestCase)]
public class SubsectionControllerTests
{
    private readonly SubsectionController _subsectionController;

    private readonly Mock<ISubsectionService> _subsectionServiceMock;

    /// <summary>
    /// Only constructor.
    /// </summary>
    public SubsectionControllerTests()
    {
        _subsectionServiceMock = new Mock<ISubsectionService>(MockBehavior.Strict);

        _subsectionController = new SubsectionController(_subsectionServiceMock.Object);
    }

    /// <summary>
    /// Function that is run after each test.
    /// </summary>
    [TearDown]
    public void TearDown()
    {
        _subsectionServiceMock.VerifyAll();
    }

    #region GetAllAsync Tests

    /// <summary>
    /// Tests that <see cref="SubsectionController.GetAllAsync"/> returns a 200 result containing every subsection.
    /// </summary>
    [Test]
    public async Task GetAllAsync_ReturnsOK_SuccessTest()
    {
        #region Setup

        var id1 = Guid.NewGuid();
        var gardenPlotId1 = Guid.NewGuid();
        var name1 = "Raised Bed 1";
        var id2 = Guid.NewGuid();
        var gardenPlotId2 = Guid.NewGuid();
        var name2 = "Raised Bed 2";

        var subsections = new List<Subsection>
        {
            new Subsection { Id = id1, GardenPlotIdPreferred = gardenPlotId1, Name = name1 },
            new Subsection { Id = id2, GardenPlotIdPreferred = gardenPlotId2, Name = name2 },
        };

        _subsectionServiceMock.Setup(mock => mock.GetAllAsync())
            .ReturnsAsync(subsections)
            .Verifiable(Times.Once);

        #endregion Setup

        var result = await _subsectionController.GetAllAsync();

        Assert.That(result.Result, Is.TypeOf<OkObjectResult>());

        var subsectionResults = ((OkObjectResult)result.Result).Value as List<SubsectionResponseDto>;
        Assert.That(subsectionResults, Is.Not.Null);
        Assert.That(subsectionResults, Has.Count.EqualTo(2));

        Assert.Multiple(() =>
        {
            Assert.That(subsectionResults[0].Id, Is.EqualTo(id1));
            Assert.That(subsectionResults[0].GardenPlotIdPreferred, Is.EqualTo(gardenPlotId1));
            Assert.That(subsectionResults[0].Name, Is.EqualTo(name1));
            Assert.That(subsectionResults[1].Id, Is.EqualTo(id2));
            Assert.That(subsectionResults[1].GardenPlotIdPreferred, Is.EqualTo(gardenPlotId2));
            Assert.That(subsectionResults[1].Name, Is.EqualTo(name2));
        });
    }

    /// <summary>
    /// Tests that <see cref="SubsectionController.GetAllAsync"/> returns a 200 result with an empty list when there are no subsections.
    /// </summary>
    [Test]
    public async Task GetAllAsync_ReturnsOK_WhenNoDataFound_SuccessTest()
    {
        #region Setup

        var returnedSubsections = new List<Subsection>();
        _subsectionServiceMock.Setup(mock => mock.GetAllAsync())
            .ReturnsAsync(returnedSubsections)
            .Verifiable(Times.Once);

        #endregion Setup

        var result = await _subsectionController.GetAllAsync();

        Assert.That(result.Result, Is.TypeOf<OkObjectResult>());

        Assert.That(((OkObjectResult)result.Result).Value, Is.Empty);
    }

    #endregion GetAllAsync Tests

    #region GetByIdAsync Tests

    /// <summary>
    /// Tests that <see cref="SubsectionController.GetByIdAsync"/> returns a 200 result containing the subsection.
    /// </summary>
    [Test]
    public async Task GetByIdAsync_ReturnsOK_SuccessTest()
    {
        #region Setup

        var id = Guid.NewGuid();
        var gardenPlotId = Guid.NewGuid();
        var name = "Raised Bed A";

        var returnedSubsection = new Subsection { Id = id, GardenPlotIdPreferred = gardenPlotId, Name = name };
        _subsectionServiceMock.Setup(mock => mock.GetByIdAsync(id))
            .ReturnsAsync(returnedSubsection)
            .Verifiable(Times.Once);

        #endregion Setup

        var result = await _subsectionController.GetByIdAsync(id);

        Assert.That(result.Result, Is.TypeOf<OkObjectResult>());

        var subsectionResult = ((OkObjectResult)result.Result).Value as SubsectionResponseDto;
        Assert.That(subsectionResult, Is.Not.Null);

        Assert.Multiple(() =>
        {
            Assert.That(subsectionResult.Id, Is.EqualTo(id));
            Assert.That(subsectionResult.GardenPlotIdPreferred, Is.EqualTo(gardenPlotId));
            Assert.That(subsectionResult.Name, Is.EqualTo(name));
        });
    }

    /// <summary>
    /// Tests that <see cref="SubsectionController.GetByIdAsync"/> returns a 404 result when the subsection is not found.
    /// </summary>
    [Test]
    public async Task GetByIdAsync_ReturnsNotFound_SuccessTest()
    {
        #region Setup

        var id = Guid.NewGuid();

        _subsectionServiceMock.Setup(mock => mock.GetByIdAsync(id))
            .ReturnsAsync((Subsection?)null)
            .Verifiable(Times.Once);

        #endregion Setup

        var result = await _subsectionController.GetByIdAsync(id);

        Assert.That(result.Result, Is.TypeOf<NotFoundResult>());
    }

    #endregion GetByIdAsync Tests

    #region CreateAsync Tests

    /// <summary>
    /// Tests that <see cref="SubsectionController.CreateAsync"/> returns a 201 result that points at the get by ID endpoint.
    /// </summary>
    [Test]
    public async Task CreateAsync_ReturnsCreated_SuccessTest()
    {
        #region Setup

        var id = Guid.NewGuid();
        var gardenPlotId = Guid.NewGuid();
        var name = "Raised Bed A";
        var subsectionTypeId = 4;
        var geometry = "POLYGON((0 0, 1 0, 1 1, 0 0))";
        var areaSquareFoot = 100m;
        var notes = "Test notes";
        var description = "Test description";
        var requestDto = new SubsectionRequestDto
        {
            GardenPlotIdPreferred = gardenPlotId.ToString(),
            SubsectionTypeId = subsectionTypeId,
            Name = name,
            Geometry = geometry,
            AreaSquareFoot = areaSquareFoot,
            Notes = notes,
            Description = description,
        };

        var returnedSubsection = new Subsection { Id = id, GardenPlotIdPreferred = gardenPlotId, Name = name };
        _subsectionServiceMock.Setup(mock => mock.CreateAsync(It.Is<Subsection>(subsection =>
                subsection.Id == Guid.Empty && subsection.GardenPlotIdPreferred == gardenPlotId && subsection.SubsectionTypeId == subsectionTypeId
                && subsection.Name == name && subsection.Geometry == geometry && subsection.AreaSquareFoot == areaSquareFoot
                && subsection.Notes == notes && subsection.Description == description)))
            .ReturnsAsync(returnedSubsection)
            .Verifiable(Times.Once);

        #endregion Setup

        var result = await _subsectionController.CreateAsync(requestDto);

        Assert.That(result.Result, Is.TypeOf<CreatedAtActionResult>());

        var createdResult = (CreatedAtActionResult)result.Result;

        // The framework finds the endpoint by its action name, which must match the name in the response.
        var getByIdMethod = typeof(SubsectionController).GetMethod(nameof(SubsectionController.GetByIdAsync));
        var actionName = getByIdMethod!.GetCustomAttribute<ActionNameAttribute>()?.Name;

        var subsectionResult = createdResult.Value as SubsectionResponseDto;
        Assert.That(subsectionResult, Is.Not.Null);

        Assert.Multiple(() =>
        {
            Assert.That(createdResult.StatusCode, Is.EqualTo(StatusCodes.Status201Created));
            Assert.That(createdResult.ActionName, Is.EqualTo(actionName));
            Assert.That(createdResult.RouteValues!["id"], Is.EqualTo(id));
            Assert.That(subsectionResult.Id, Is.EqualTo(id));
            Assert.That(subsectionResult.GardenPlotIdPreferred, Is.EqualTo(gardenPlotId));
            Assert.That(subsectionResult.Name, Is.EqualTo(name));
        });
    }

    /// <summary>
    /// Tests that <see cref="SubsectionController.CreateAsync"/> returns a 400 result without saving when the garden plot ID is not a GUID.
    /// </summary>
    [Test]
    public async Task CreateAsync_ReturnsBadRequest_WhenGardenPlotIdIsNotAGuid_SuccessTest()
    {
        #region Setup

        var subsectionTypeId = 4;
        var name = "Raised Bed";
        var geometry = "POLYGON((0 0, 1 0, 1 1, 0 0))";
        var areaSquareFoot = 100m;
        var notes = "Test notes";
        var description = "Test description";
        var requestDto = new SubsectionRequestDto
        {
            GardenPlotIdPreferred = "not-a-guid",
            SubsectionTypeId = subsectionTypeId,
            Name = name,
            Geometry = geometry,
            AreaSquareFoot = areaSquareFoot,
            Notes = notes,
            Description = description,
        };

        #endregion Setup

        var result = await _subsectionController.CreateAsync(requestDto);

        Assert.That(result.Result, Is.TypeOf<BadRequestObjectResult>());
        Assert.That(((BadRequestObjectResult)result.Result).Value, Is.EqualTo("The garden plot ID must be a valid GUID."));
    }

    #endregion CreateAsync Tests

    #region UpdateAsync Tests

    /// <summary>
    /// Tests that <see cref="SubsectionController.UpdateAsync"/> updates the subsection from the route ID and returns a 200 result.
    /// </summary>
    [Test]
    public async Task UpdateAsync_ReturnsOK_SuccessTest()
    {
        #region Setup

        var id = Guid.NewGuid();
        var gardenPlotId = Guid.NewGuid();
        var name = "Raised Bed A";
        var subsectionTypeId = 4;
        var geometry = "POLYGON((0 0, 1 0, 1 1, 0 0))";
        var areaSquareFoot = 100m;
        var notes = "Test notes";
        var description = "Test description";
        var requestDto = new SubsectionRequestDto
        {
            GardenPlotIdPreferred = gardenPlotId.ToString(),
            SubsectionTypeId = subsectionTypeId,
            Name = name,
            Geometry = geometry,
            AreaSquareFoot = areaSquareFoot,
            Notes = notes,
            Description = description,
        };

        var returnedSubsection = new Subsection { Id = id, GardenPlotIdPreferred = gardenPlotId, Name = name };
        _subsectionServiceMock.Setup(mock => mock.UpdateAsync(It.Is<Subsection>(subsection =>
                subsection.Id == id && subsection.GardenPlotIdPreferred == gardenPlotId && subsection.SubsectionTypeId == subsectionTypeId
                && subsection.Name == name && subsection.Geometry == geometry && subsection.AreaSquareFoot == areaSquareFoot
                && subsection.Notes == notes && subsection.Description == description)))
            .ReturnsAsync(returnedSubsection)
            .Verifiable(Times.Once);

        #endregion Setup

        var result = await _subsectionController.UpdateAsync(id, requestDto);

        Assert.That(result.Result, Is.TypeOf<OkObjectResult>());

        var subsectionResult = ((OkObjectResult)result.Result).Value as SubsectionResponseDto;
        Assert.That(subsectionResult, Is.Not.Null);

        Assert.Multiple(() =>
        {
            Assert.That(subsectionResult.Id, Is.EqualTo(id));
            Assert.That(subsectionResult.GardenPlotIdPreferred, Is.EqualTo(gardenPlotId));
            Assert.That(subsectionResult.Name, Is.EqualTo(name));
        });
    }

    /// <summary>
    /// Tests that <see cref="SubsectionController.UpdateAsync"/> returns a 404 result when the subsection does not exist.
    /// </summary>
    [Test]
    public async Task UpdateAsync_ReturnsNotFound_SuccessTest()
    {
        #region Setup

        var id = Guid.NewGuid();
        var gardenPlotId = Guid.NewGuid();
        var name = "Raised Bed A";
        var subsectionTypeId = 4;
        var geometry = "POLYGON((0 0, 1 0, 1 1, 0 0))";
        var areaSquareFoot = 100m;
        var notes = "Test notes";
        var description = "Test description";
        var requestDto = new SubsectionRequestDto
        {
            GardenPlotIdPreferred = gardenPlotId.ToString(),
            SubsectionTypeId = subsectionTypeId,
            Name = name,
            Geometry = geometry,
            AreaSquareFoot = areaSquareFoot,
            Notes = notes,
            Description = description,
        };

        _subsectionServiceMock.Setup(mock => mock.UpdateAsync(It.Is<Subsection>(subsection =>
                subsection.Id == id && subsection.GardenPlotIdPreferred == gardenPlotId && subsection.SubsectionTypeId == subsectionTypeId
                && subsection.Name == name && subsection.Geometry == geometry && subsection.AreaSquareFoot == areaSquareFoot
                && subsection.Notes == notes && subsection.Description == description)))
            .ReturnsAsync((Subsection?)null)
            .Verifiable(Times.Once);

        #endregion Setup

        var result = await _subsectionController.UpdateAsync(id, requestDto);

        Assert.That(result.Result, Is.TypeOf<NotFoundResult>());
    }

    /// <summary>
    /// Tests that <see cref="SubsectionController.UpdateAsync"/> returns a 400 result without saving when the garden plot ID is not a GUID.
    /// </summary>
    [Test]
    public async Task UpdateAsync_ReturnsBadRequest_WhenGardenPlotIdIsNotAGuid_SuccessTest()
    {
        #region Setup

        var id = Guid.NewGuid();
        var subsectionTypeId = 4;
        var name = "Raised Bed";
        var geometry = "POLYGON((0 0, 1 0, 1 1, 0 0))";
        var areaSquareFoot = 100m;
        var notes = "Test notes";
        var description = "Test description";
        var requestDto = new SubsectionRequestDto
        {
            GardenPlotIdPreferred = "not-a-guid",
            SubsectionTypeId = subsectionTypeId,
            Name = name,
            Geometry = geometry,
            AreaSquareFoot = areaSquareFoot,
            Notes = notes,
            Description = description,
        };

        #endregion Setup

        var result = await _subsectionController.UpdateAsync(id, requestDto);

        Assert.That(result.Result, Is.TypeOf<BadRequestObjectResult>());
        Assert.That(((BadRequestObjectResult)result.Result).Value, Is.EqualTo("The garden plot ID must be a valid GUID."));
    }

    #endregion UpdateAsync Tests

    #region DeleteAsync Tests

    /// <summary>
    /// Tests that <see cref="SubsectionController.DeleteAsync"/> returns a 204 result when the subsection is deleted.
    /// </summary>
    [Test]
    public async Task DeleteAsync_ReturnsNoContent_SuccessTest()
    {
        #region Setup

        var id = Guid.NewGuid();

        _subsectionServiceMock.Setup(mock => mock.DeleteAsync(id))
            .ReturnsAsync(true)
            .Verifiable(Times.Once);

        #endregion Setup

        var result = await _subsectionController.DeleteAsync(id);

        Assert.That(result, Is.TypeOf<NoContentResult>());
    }

    /// <summary>
    /// Tests that <see cref="SubsectionController.DeleteAsync"/> returns a 404 result when there is no subsection to delete.
    /// </summary>
    [Test]
    public async Task DeleteAsync_ReturnsNotFound_SuccessTest()
    {
        #region Setup

        var id = Guid.NewGuid();

        _subsectionServiceMock.Setup(mock => mock.DeleteAsync(id))
            .ReturnsAsync(false)
            .Verifiable(Times.Once);

        #endregion Setup

        var result = await _subsectionController.DeleteAsync(id);

        Assert.That(result, Is.TypeOf<NotFoundResult>());
    }

    #endregion DeleteAsync Tests
}
