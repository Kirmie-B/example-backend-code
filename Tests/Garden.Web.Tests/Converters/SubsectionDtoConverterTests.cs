using Garden.DataTransferObjects;
using Garden.Models;
using Garden.Web.Converters;

namespace Garden.Web.Tests.Converters;

/// <summary>
/// Class containing unit tests for the <see cref="SubsectionDtoConverter"/> class.
/// </summary>
[TestFixture]
public class SubsectionDtoConverterTests
{
    #region ConvertToModel Tests

    /// <summary>
    /// Tests that <see cref="SubsectionDtoConverter.ConvertToModel(SubsectionRequestDto, Guid)"/> copies every value and leaves the ID for the database to generate.
    /// </summary>
    [Test]
    public void ConvertToModel_ReturnCorrectModel_SuccessTest()
    {
        #region Setup

        var gardenPlotId = Guid.NewGuid();
        var subsectionTypeId = 1;
        var name = "North Bed";
        var geometry = "POLYGON((0 0, 1 0, 1 1, 0 0))";
        var areaSquareFoot = 100m;
        var notes = "Test notes";
        var description = "Test description";

        var requestDto = new SubsectionRequestDto
        {
            SubsectionTypeId = subsectionTypeId,
            Name = name,
            Geometry = geometry,
            AreaSquareFoot = areaSquareFoot,
            Notes = notes,
            Description = description,
        };

        #endregion Setup

        var result = SubsectionDtoConverter.ConvertToModel(requestDto, gardenPlotId);

        Assert.Multiple(() =>
        {
            Assert.That(result.Id, Is.EqualTo(Guid.Empty));
            Assert.That(result.GardenPlotIdPreferred, Is.EqualTo(gardenPlotId));
            Assert.That(result.SubsectionTypeId, Is.EqualTo(subsectionTypeId));
            Assert.That(result.Name, Is.EqualTo(name));
            Assert.That(result.Geometry, Is.EqualTo(geometry));
            Assert.That(result.AreaSquareFoot, Is.EqualTo(areaSquareFoot));
            Assert.That(result.Notes, Is.EqualTo(notes));
            Assert.That(result.Description, Is.EqualTo(description));
        });
    }

    /// <summary>
    /// Tests that <see cref="SubsectionDtoConverter.ConvertToModel(SubsectionRequestDto, Guid)"/> leaves optional values empty when only the required ones are given.
    /// </summary>
    [Test]
    public void ConvertToModel_ReturnCorrectModel_RequiredPropertiesOnly_SuccessTest()
    {
        #region Setup

        var gardenPlotId = Guid.NewGuid();
        var subsectionTypeId = 1;
        var name = "North Bed";
        var geometry = "POLYGON((0 0, 1 0, 1 1, 0 0))";

        var requestDto = new SubsectionRequestDto
        {
            SubsectionTypeId = subsectionTypeId,
            Name = name,
            Geometry = geometry,
        };

        #endregion Setup

        var result = SubsectionDtoConverter.ConvertToModel(requestDto, gardenPlotId);

        Assert.Multiple(() =>
        {
            Assert.That(result.Id, Is.EqualTo(Guid.Empty));
            Assert.That(result.GardenPlotIdPreferred, Is.EqualTo(gardenPlotId));
            Assert.That(result.SubsectionTypeId, Is.EqualTo(subsectionTypeId));
            Assert.That(result.Name, Is.EqualTo(name));
            Assert.That(result.Geometry, Is.EqualTo(geometry));
            Assert.That(result.AreaSquareFoot, Is.Null);
            Assert.That(result.Notes, Is.Null);
            Assert.That(result.Description, Is.Null);
        });
    }

    /// <summary>
    /// Tests that <see cref="SubsectionDtoConverter.ConvertToModel(SubsectionRequestDto, Guid, Guid)"/> copies every value and uses the ID of the existing item.
    /// </summary>
    [Test]
    public void ConvertToModel_ReturnCorrectModel_ExistingId_SuccessTest()
    {
        #region Setup

        var existingId = Guid.NewGuid();
        var gardenPlotId = Guid.NewGuid();
        var subsectionTypeId = 1;
        var name = "North Bed";
        var geometry = "POLYGON((0 0, 1 0, 1 1, 0 0))";
        var areaSquareFoot = 100m;
        var notes = "Test notes";
        var description = "Test description";

        var requestDto = new SubsectionRequestDto
        {
            SubsectionTypeId = subsectionTypeId,
            Name = name,
            Geometry = geometry,
            AreaSquareFoot = areaSquareFoot,
            Notes = notes,
            Description = description,
        };

        #endregion Setup

        var result = SubsectionDtoConverter.ConvertToModel(requestDto, gardenPlotId, existingId);

        Assert.Multiple(() =>
        {
            Assert.That(result.Id, Is.EqualTo(existingId));
            Assert.That(result.GardenPlotIdPreferred, Is.EqualTo(gardenPlotId));
            Assert.That(result.SubsectionTypeId, Is.EqualTo(subsectionTypeId));
            Assert.That(result.Name, Is.EqualTo(name));
            Assert.That(result.Geometry, Is.EqualTo(geometry));
            Assert.That(result.AreaSquareFoot, Is.EqualTo(areaSquareFoot));
            Assert.That(result.Notes, Is.EqualTo(notes));
            Assert.That(result.Description, Is.EqualTo(description));
        });
    }

    #endregion ConvertToModel Tests

    #region ConvertToDto Tests

    /// <summary>
    /// Tests that <see cref="SubsectionDtoConverter.ConvertToDto"/> copies every value to the response DTO.
    /// </summary>
    [Test]
    public void ConvertToDto_ReturnCorrectDto_SuccessTest()
    {
        #region Setup

        var id = Guid.NewGuid();
        var gardenPlotId = Guid.NewGuid();
        var created = DateTime.UtcNow.AddDays(-10);
        var updated = DateTime.UtcNow.AddDays(-9);
        var subsectionTypeId = 1;
        var name = "North Bed";
        var geometry = "POLYGON((0 0, 1 0, 1 1, 0 0))";
        var areaSquareFoot = 100m;
        var notes = "Test notes";
        var description = "Test description";

        var subsection = new Subsection
        {
            Id = id,
            GardenPlotIdPreferred = gardenPlotId,
            Created = created,
            Updated = updated,
            SubsectionTypeId = subsectionTypeId,
            Name = name,
            Geometry = geometry,
            AreaSquareFoot = areaSquareFoot,
            Notes = notes,
            Description = description,
        };

        #endregion Setup

        var result = SubsectionDtoConverter.ConvertToDto(subsection);

        Assert.Multiple(() =>
        {
            Assert.That(result.Id, Is.EqualTo(id));
            Assert.That(result.GardenPlotIdPreferred, Is.EqualTo(gardenPlotId));
            Assert.That(result.Created, Is.EqualTo(created));
            Assert.That(result.Updated, Is.EqualTo(updated));
            Assert.That(result.SubsectionTypeId, Is.EqualTo(subsectionTypeId));
            Assert.That(result.Name, Is.EqualTo(name));
            Assert.That(result.Geometry, Is.EqualTo(geometry));
            Assert.That(result.AreaSquareFoot, Is.EqualTo(areaSquareFoot));
            Assert.That(result.Notes, Is.EqualTo(notes));
            Assert.That(result.Description, Is.EqualTo(description));
        });
    }

    /// <summary>
    /// Tests that <see cref="SubsectionDtoConverter.ConvertToDto"/> leaves optional values empty when the model only has the required ones.
    /// </summary>
    [Test]
    public void ConvertToDto_ReturnCorrectDto_RequiredPropertiesOnly_SuccessTest()
    {
        #region Setup

        var id = Guid.NewGuid();
        var gardenPlotId = Guid.NewGuid();
        var subsectionTypeId = 1;
        var name = "North Bed";
        var geometry = "POLYGON((0 0, 1 0, 1 1, 0 0))";

        var subsection = new Subsection
        {
            Id = id,
            GardenPlotIdPreferred = gardenPlotId,
            SubsectionTypeId = subsectionTypeId,
            Name = name,
            Geometry = geometry,
        };

        #endregion Setup

        var result = SubsectionDtoConverter.ConvertToDto(subsection);

        Assert.Multiple(() =>
        {
            Assert.That(result.Id, Is.EqualTo(id));
            Assert.That(result.GardenPlotIdPreferred, Is.EqualTo(gardenPlotId));
            Assert.That(result.SubsectionTypeId, Is.EqualTo(subsectionTypeId));
            Assert.That(result.Name, Is.EqualTo(name));
            Assert.That(result.Geometry, Is.EqualTo(geometry));
            Assert.That(result.AreaSquareFoot, Is.Null);
            Assert.That(result.Notes, Is.Null);
            Assert.That(result.Description, Is.Null);
        });
    }

    #endregion ConvertToDto Tests

    #region ConvertToDtoList Tests

    /// <summary>
    /// Tests that <see cref="SubsectionDtoConverter.ConvertToDtoList"/> converts every model and keeps their order.
    /// </summary>
    [Test]
    public void ConvertToDtoList_ReturnCorrectDtoList_SuccessTest()
    {
        #region Setup

        var id1 = Guid.NewGuid();
        var gardenPlotId1 = Guid.NewGuid();
        var created1 = DateTime.UtcNow.AddDays(-10);
        var updated1 = DateTime.UtcNow.AddDays(-9);
        var subsectionTypeId1 = 1;
        var name1 = "North Bed";
        var geometry1 = "POLYGON((0 0, 1 0, 1 1, 0 0))";
        var areaSquareFoot1 = 100m;
        var notes1 = "Test notes";
        var description1 = "Test description";

        var id2 = Guid.NewGuid();
        var gardenPlotId2 = Guid.NewGuid();
        var created2 = DateTime.UtcNow.AddDays(-5);
        var updated2 = DateTime.UtcNow.AddDays(-4);
        var subsectionTypeId2 = 2;
        var name2 = "South Bed";
        var geometry2 = "POLYGON((0 0, 2 0, 2 2, 0 0))";
        var areaSquareFoot2 = 200m;
        var notes2 = "Test notes 2";
        var description2 = "Test description 2";

        var subsections = new List<Subsection>
        {
            new Subsection
            {
                Id = id1,
                GardenPlotIdPreferred = gardenPlotId1,
                Created = created1,
                Updated = updated1,
                SubsectionTypeId = subsectionTypeId1,
                Name = name1,
                Geometry = geometry1,
                AreaSquareFoot = areaSquareFoot1,
                Notes = notes1,
                Description = description1,
            },
            new Subsection
            {
                Id = id2,
                GardenPlotIdPreferred = gardenPlotId2,
                Created = created2,
                Updated = updated2,
                SubsectionTypeId = subsectionTypeId2,
                Name = name2,
                Geometry = geometry2,
                AreaSquareFoot = areaSquareFoot2,
                Notes = notes2,
                Description = description2,
            },
        };

        #endregion Setup

        var result = SubsectionDtoConverter.ConvertToDtoList(subsections);

        Assert.That(result, Has.Count.EqualTo(2));

        Assert.Multiple(() =>
        {
            Assert.That(result[0].Id, Is.EqualTo(id1));
            Assert.That(result[0].GardenPlotIdPreferred, Is.EqualTo(gardenPlotId1));
            Assert.That(result[0].Created, Is.EqualTo(created1));
            Assert.That(result[0].Updated, Is.EqualTo(updated1));
            Assert.That(result[0].SubsectionTypeId, Is.EqualTo(subsectionTypeId1));
            Assert.That(result[0].Name, Is.EqualTo(name1));
            Assert.That(result[0].Geometry, Is.EqualTo(geometry1));
            Assert.That(result[0].AreaSquareFoot, Is.EqualTo(areaSquareFoot1));
            Assert.That(result[0].Notes, Is.EqualTo(notes1));
            Assert.That(result[0].Description, Is.EqualTo(description1));
        });

        Assert.Multiple(() =>
        {
            Assert.That(result[1].Id, Is.EqualTo(id2));
            Assert.That(result[1].GardenPlotIdPreferred, Is.EqualTo(gardenPlotId2));
            Assert.That(result[1].Created, Is.EqualTo(created2));
            Assert.That(result[1].Updated, Is.EqualTo(updated2));
            Assert.That(result[1].SubsectionTypeId, Is.EqualTo(subsectionTypeId2));
            Assert.That(result[1].Name, Is.EqualTo(name2));
            Assert.That(result[1].Geometry, Is.EqualTo(geometry2));
            Assert.That(result[1].AreaSquareFoot, Is.EqualTo(areaSquareFoot2));
            Assert.That(result[1].Notes, Is.EqualTo(notes2));
            Assert.That(result[1].Description, Is.EqualTo(description2));
        });
    }

    /// <summary>
    /// Tests that <see cref="SubsectionDtoConverter.ConvertToDtoList"/> returns an empty list when there are no models.
    /// </summary>
    [Test]
    public void ConvertToDtoList_ReturnEmptyList_SuccessTest()
    {
        #region Setup

        var subsections = new List<Subsection>();

        #endregion Setup

        var result = SubsectionDtoConverter.ConvertToDtoList(subsections);

        Assert.That(result, Is.Empty);
    }

    #endregion ConvertToDtoList Tests
}
