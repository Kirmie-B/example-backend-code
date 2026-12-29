using Garden.DataTransferObjects;
using Garden.Models;
using Garden.Web.Converters;

namespace Garden.Web.Tests.Converters;

/// <summary>
/// Class containing unit tests for the <see cref="GardenPlotDtoConverter"/> class.
/// </summary>
[TestFixture]
public class GardenPlotDtoConverterTests
{
    #region ConvertToModel Tests

    /// <summary>
    /// Tests that <see cref="GardenPlotDtoConverter.ConvertToModel(GardenPlotRequestDto)"/> copies every value and leaves the ID for the database to generate.
    /// </summary>
    [Test]
    public void ConvertToModel_ReturnCorrectModel_SuccessTest()
    {
        #region Setup

        var name = "Backyard";
        var totalAreaSquareFoot = 500m;
        var trueNorthDegrees = 45m;
        var latitude = 40.7128m;
        var longitude = -74.0060m;
        var notes = "Test notes";
        var description = "Test description";

        var requestDto = new GardenPlotRequestDto
        {
            Name = name,
            TotalAreaSquareFoot = totalAreaSquareFoot,
            TrueNorthDegrees = trueNorthDegrees,
            Latitude = latitude,
            Longitude = longitude,
            Notes = notes,
            Description = description,
        };

        #endregion Setup

        var result = GardenPlotDtoConverter.ConvertToModel(requestDto);

        Assert.Multiple(() =>
        {
            Assert.That(result.Id, Is.EqualTo(Guid.Empty));
            Assert.That(result.Name, Is.EqualTo(name));
            Assert.That(result.TotalAreaSquareFoot, Is.EqualTo(totalAreaSquareFoot));
            Assert.That(result.TrueNorthDegrees, Is.EqualTo(trueNorthDegrees));
            Assert.That(result.Latitude, Is.EqualTo(latitude));
            Assert.That(result.Longitude, Is.EqualTo(longitude));
            Assert.That(result.Notes, Is.EqualTo(notes));
            Assert.That(result.Description, Is.EqualTo(description));
        });
    }

    /// <summary>
    /// Tests that <see cref="GardenPlotDtoConverter.ConvertToModel(GardenPlotRequestDto)"/> leaves optional values empty when only the required ones are given.
    /// </summary>
    [Test]
    public void ConvertToModel_ReturnCorrectModel_RequiredPropertiesOnly_SuccessTest()
    {
        #region Setup

        var name = "Backyard";

        var requestDto = new GardenPlotRequestDto
        {
            Name = name,
        };

        #endregion Setup

        var result = GardenPlotDtoConverter.ConvertToModel(requestDto);

        Assert.Multiple(() =>
        {
            Assert.That(result.Id, Is.EqualTo(Guid.Empty));
            Assert.That(result.Name, Is.EqualTo(name));
            Assert.That(result.TotalAreaSquareFoot, Is.Null);
            Assert.That(result.TrueNorthDegrees, Is.Null);
            Assert.That(result.Latitude, Is.Null);
            Assert.That(result.Longitude, Is.Null);
            Assert.That(result.Notes, Is.Null);
            Assert.That(result.Description, Is.Null);
        });
    }

    /// <summary>
    /// Tests that <see cref="GardenPlotDtoConverter.ConvertToModel(GardenPlotRequestDto, Guid)"/> copies every value and uses the ID of the existing item.
    /// </summary>
    [Test]
    public void ConvertToModel_ReturnCorrectModel_ExistingId_SuccessTest()
    {
        #region Setup

        var existingId = Guid.NewGuid();
        var name = "Backyard";
        var totalAreaSquareFoot = 500m;
        var trueNorthDegrees = 45m;
        var latitude = 40.7128m;
        var longitude = -74.0060m;
        var notes = "Test notes";
        var description = "Test description";

        var requestDto = new GardenPlotRequestDto
        {
            Name = name,
            TotalAreaSquareFoot = totalAreaSquareFoot,
            TrueNorthDegrees = trueNorthDegrees,
            Latitude = latitude,
            Longitude = longitude,
            Notes = notes,
            Description = description,
        };

        #endregion Setup

        var result = GardenPlotDtoConverter.ConvertToModel(requestDto, existingId);

        Assert.Multiple(() =>
        {
            Assert.That(result.Id, Is.EqualTo(existingId));
            Assert.That(result.Name, Is.EqualTo(name));
            Assert.That(result.TotalAreaSquareFoot, Is.EqualTo(totalAreaSquareFoot));
            Assert.That(result.TrueNorthDegrees, Is.EqualTo(trueNorthDegrees));
            Assert.That(result.Latitude, Is.EqualTo(latitude));
            Assert.That(result.Longitude, Is.EqualTo(longitude));
            Assert.That(result.Notes, Is.EqualTo(notes));
            Assert.That(result.Description, Is.EqualTo(description));
        });
    }

    #endregion ConvertToModel Tests

    #region ConvertToDto Tests

    /// <summary>
    /// Tests that <see cref="GardenPlotDtoConverter.ConvertToDto"/> copies every value to the response DTO.
    /// </summary>
    [Test]
    public void ConvertToDto_ReturnCorrectDto_SuccessTest()
    {
        #region Setup

        var id = Guid.NewGuid();
        var created = DateTime.UtcNow.AddDays(-10);
        var updated = DateTime.UtcNow.AddDays(-9);
        var name = "Backyard";
        var totalAreaSquareFoot = 500m;
        var trueNorthDegrees = 45m;
        var latitude = 40.7128m;
        var longitude = -74.0060m;
        var notes = "Test notes";
        var description = "Test description";

        var gardenPlot = new GardenPlot
        {
            Id = id,
            Created = created,
            Updated = updated,
            Name = name,
            TotalAreaSquareFoot = totalAreaSquareFoot,
            TrueNorthDegrees = trueNorthDegrees,
            Latitude = latitude,
            Longitude = longitude,
            Notes = notes,
            Description = description,
        };

        #endregion Setup

        var result = GardenPlotDtoConverter.ConvertToDto(gardenPlot);

        Assert.Multiple(() =>
        {
            Assert.That(result.Id, Is.EqualTo(id));
            Assert.That(result.Created, Is.EqualTo(created));
            Assert.That(result.Updated, Is.EqualTo(updated));
            Assert.That(result.Name, Is.EqualTo(name));
            Assert.That(result.TotalAreaSquareFoot, Is.EqualTo(totalAreaSquareFoot));
            Assert.That(result.TrueNorthDegrees, Is.EqualTo(trueNorthDegrees));
            Assert.That(result.Latitude, Is.EqualTo(latitude));
            Assert.That(result.Longitude, Is.EqualTo(longitude));
            Assert.That(result.Notes, Is.EqualTo(notes));
            Assert.That(result.Description, Is.EqualTo(description));
        });
    }

    /// <summary>
    /// Tests that <see cref="GardenPlotDtoConverter.ConvertToDto"/> leaves optional values empty when the model only has the required ones.
    /// </summary>
    [Test]
    public void ConvertToDto_ReturnCorrectDto_RequiredPropertiesOnly_SuccessTest()
    {
        #region Setup

        var id = Guid.NewGuid();
        var name = "Backyard";

        var gardenPlot = new GardenPlot
        {
            Id = id,
            Name = name,
        };

        #endregion Setup

        var result = GardenPlotDtoConverter.ConvertToDto(gardenPlot);

        Assert.Multiple(() =>
        {
            Assert.That(result.Id, Is.EqualTo(id));
            Assert.That(result.Name, Is.EqualTo(name));
            Assert.That(result.TotalAreaSquareFoot, Is.Null);
            Assert.That(result.TrueNorthDegrees, Is.Null);
            Assert.That(result.Latitude, Is.Null);
            Assert.That(result.Longitude, Is.Null);
            Assert.That(result.Notes, Is.Null);
            Assert.That(result.Description, Is.Null);
        });
    }

    #endregion ConvertToDto Tests

    #region ConvertToDtoList Tests

    /// <summary>
    /// Tests that <see cref="GardenPlotDtoConverter.ConvertToDtoList"/> converts every model and keeps their order.
    /// </summary>
    [Test]
    public void ConvertToDtoList_ReturnCorrectDtoList_SuccessTest()
    {
        #region Setup

        var id1 = Guid.NewGuid();
        var created1 = DateTime.UtcNow.AddDays(-10);
        var updated1 = DateTime.UtcNow.AddDays(-9);
        var name1 = "Backyard";
        var totalAreaSquareFoot1 = 500m;
        var trueNorthDegrees1 = 45m;
        var latitude1 = 40.7128m;
        var longitude1 = -74.0060m;
        var notes1 = "Test notes";
        var description1 = "Test description";

        var id2 = Guid.NewGuid();
        var created2 = DateTime.UtcNow.AddDays(-5);
        var updated2 = DateTime.UtcNow.AddDays(-4);
        var name2 = "Front Yard";
        var totalAreaSquareFoot2 = 750m;
        var trueNorthDegrees2 = 90m;
        var latitude2 = 40.8128m;
        var longitude2 = -74.1060m;
        var notes2 = "Test notes 2";
        var description2 = "Test description 2";

        var gardenPlots = new List<GardenPlot>
        {
            new GardenPlot
            {
                Id = id1,
                Created = created1,
                Updated = updated1,
                Name = name1,
                TotalAreaSquareFoot = totalAreaSquareFoot1,
                TrueNorthDegrees = trueNorthDegrees1,
                Latitude = latitude1,
                Longitude = longitude1,
                Notes = notes1,
                Description = description1,
            },
            new GardenPlot
            {
                Id = id2,
                Created = created2,
                Updated = updated2,
                Name = name2,
                TotalAreaSquareFoot = totalAreaSquareFoot2,
                TrueNorthDegrees = trueNorthDegrees2,
                Latitude = latitude2,
                Longitude = longitude2,
                Notes = notes2,
                Description = description2,
            },
        };

        #endregion Setup

        var result = GardenPlotDtoConverter.ConvertToDtoList(gardenPlots);

        Assert.That(result, Has.Count.EqualTo(2));

        Assert.Multiple(() =>
        {
            Assert.That(result[0].Id, Is.EqualTo(id1));
            Assert.That(result[0].Created, Is.EqualTo(created1));
            Assert.That(result[0].Updated, Is.EqualTo(updated1));
            Assert.That(result[0].Name, Is.EqualTo(name1));
            Assert.That(result[0].TotalAreaSquareFoot, Is.EqualTo(totalAreaSquareFoot1));
            Assert.That(result[0].TrueNorthDegrees, Is.EqualTo(trueNorthDegrees1));
            Assert.That(result[0].Latitude, Is.EqualTo(latitude1));
            Assert.That(result[0].Longitude, Is.EqualTo(longitude1));
            Assert.That(result[0].Notes, Is.EqualTo(notes1));
            Assert.That(result[0].Description, Is.EqualTo(description1));
        });

        Assert.Multiple(() =>
        {
            Assert.That(result[1].Id, Is.EqualTo(id2));
            Assert.That(result[1].Created, Is.EqualTo(created2));
            Assert.That(result[1].Updated, Is.EqualTo(updated2));
            Assert.That(result[1].Name, Is.EqualTo(name2));
            Assert.That(result[1].TotalAreaSquareFoot, Is.EqualTo(totalAreaSquareFoot2));
            Assert.That(result[1].TrueNorthDegrees, Is.EqualTo(trueNorthDegrees2));
            Assert.That(result[1].Latitude, Is.EqualTo(latitude2));
            Assert.That(result[1].Longitude, Is.EqualTo(longitude2));
            Assert.That(result[1].Notes, Is.EqualTo(notes2));
            Assert.That(result[1].Description, Is.EqualTo(description2));
        });
    }

    /// <summary>
    /// Tests that <see cref="GardenPlotDtoConverter.ConvertToDtoList"/> returns an empty list when there are no models.
    /// </summary>
    [Test]
    public void ConvertToDtoList_ReturnEmptyList_SuccessTest()
    {
        #region Setup

        var gardenPlots = new List<GardenPlot>();

        #endregion Setup

        var result = GardenPlotDtoConverter.ConvertToDtoList(gardenPlots);

        Assert.That(result, Is.Empty);
    }

    #endregion ConvertToDtoList Tests
}
