using Garden.DataTransferObjects;
using Garden.Models;
using Garden.Web.Converters;

namespace Garden.Web.Tests.Converters;

/// <summary>
/// Class containing unit tests for the <see cref="SubsectionTypeDtoConverter"/> class.
/// </summary>
[TestFixture]
public class SubsectionTypeDtoConverterTests
{
    #region ConvertToModel Tests

    /// <summary>
    /// Tests that <see cref="SubsectionTypeDtoConverter.ConvertToModel(SubsectionTypeRequestDto)"/> copies every value and leaves the ID for the database to generate.
    /// </summary>
    [Test]
    public void ConvertToModel_ReturnCorrectModel_SuccessTest()
    {
        #region Setup

        var name = "Walkway";
        var description = "Walkway areas";

        var requestDto = new SubsectionTypeRequestDto
        {
            Name = name,
            Description = description,
        };

        #endregion Setup

        var result = SubsectionTypeDtoConverter.ConvertToModel(requestDto);

        Assert.Multiple(() =>
        {
            Assert.That(result.Id, Is.EqualTo(0));
            Assert.That(result.Name, Is.EqualTo(name));
            Assert.That(result.Description, Is.EqualTo(description));
        });
    }

    /// <summary>
    /// Tests that <see cref="SubsectionTypeDtoConverter.ConvertToModel(SubsectionTypeRequestDto)"/> leaves optional values empty when only the required ones are given.
    /// </summary>
    [Test]
    public void ConvertToModel_ReturnCorrectModel_RequiredPropertiesOnly_SuccessTest()
    {
        #region Setup

        var name = "Walkway";
        var description = "Walkway areas";

        var requestDto = new SubsectionTypeRequestDto
        {
            Name = name,
            Description = description,
        };

        #endregion Setup

        var result = SubsectionTypeDtoConverter.ConvertToModel(requestDto);

        Assert.Multiple(() =>
        {
            Assert.That(result.Id, Is.EqualTo(0));
            Assert.That(result.Name, Is.EqualTo(name));
            Assert.That(result.Description, Is.EqualTo(description));
        });
    }

    /// <summary>
    /// Tests that <see cref="SubsectionTypeDtoConverter.ConvertToModel(SubsectionTypeRequestDto, int)"/> copies every value and uses the ID of the existing item.
    /// </summary>
    [Test]
    public void ConvertToModel_ReturnCorrectModel_ExistingId_SuccessTest()
    {
        #region Setup

        var existingId = 7;
        var name = "Walkway";
        var description = "Walkway areas";

        var requestDto = new SubsectionTypeRequestDto
        {
            Name = name,
            Description = description,
        };

        #endregion Setup

        var result = SubsectionTypeDtoConverter.ConvertToModel(requestDto, existingId);

        Assert.Multiple(() =>
        {
            Assert.That(result.Id, Is.EqualTo(existingId));
            Assert.That(result.Name, Is.EqualTo(name));
            Assert.That(result.Description, Is.EqualTo(description));
        });
    }

    #endregion ConvertToModel Tests

    #region ConvertToDto Tests

    /// <summary>
    /// Tests that <see cref="SubsectionTypeDtoConverter.ConvertToDto"/> copies every value to the response DTO.
    /// </summary>
    [Test]
    public void ConvertToDto_ReturnCorrectDto_SuccessTest()
    {
        #region Setup

        var id = 7;
        var created = DateTime.UtcNow.AddDays(-10);
        var updated = DateTime.UtcNow.AddDays(-9);
        var name = "Walkway";
        var description = "Walkway areas";

        var subsectionType = new SubsectionType
        {
            Id = id,
            Created = created,
            Updated = updated,
            Name = name,
            Description = description,
        };

        #endregion Setup

        var result = SubsectionTypeDtoConverter.ConvertToDto(subsectionType);

        Assert.Multiple(() =>
        {
            Assert.That(result.Id, Is.EqualTo(id));
            Assert.That(result.Created, Is.EqualTo(created));
            Assert.That(result.Updated, Is.EqualTo(updated));
            Assert.That(result.Name, Is.EqualTo(name));
            Assert.That(result.Description, Is.EqualTo(description));
        });
    }

    /// <summary>
    /// Tests that <see cref="SubsectionTypeDtoConverter.ConvertToDto"/> leaves optional values empty when the model only has the required ones.
    /// </summary>
    [Test]
    public void ConvertToDto_ReturnCorrectDto_RequiredPropertiesOnly_SuccessTest()
    {
        #region Setup

        var id = 7;
        var name = "Walkway";
        var description = "Walkway areas";

        var subsectionType = new SubsectionType
        {
            Id = id,
            Name = name,
            Description = description,
        };

        #endregion Setup

        var result = SubsectionTypeDtoConverter.ConvertToDto(subsectionType);

        Assert.Multiple(() =>
        {
            Assert.That(result.Id, Is.EqualTo(id));
            Assert.That(result.Name, Is.EqualTo(name));
            Assert.That(result.Description, Is.EqualTo(description));
        });
    }

    #endregion ConvertToDto Tests

    #region ConvertToDtoList Tests

    /// <summary>
    /// Tests that <see cref="SubsectionTypeDtoConverter.ConvertToDtoList"/> converts every model and keeps their order.
    /// </summary>
    [Test]
    public void ConvertToDtoList_ReturnCorrectDtoList_SuccessTest()
    {
        #region Setup

        var id1 = 1;
        var created1 = DateTime.UtcNow.AddDays(-10);
        var updated1 = DateTime.UtcNow.AddDays(-9);
        var name1 = "Walkway";
        var description1 = "Walkway areas";

        var id2 = 2;
        var created2 = DateTime.UtcNow.AddDays(-5);
        var updated2 = DateTime.UtcNow.AddDays(-4);
        var name2 = "Grass";
        var description2 = "Grass areas";

        var subsectionTypes = new List<SubsectionType>
        {
            new SubsectionType
            {
                Id = id1,
                Created = created1,
                Updated = updated1,
                Name = name1,
                Description = description1,
            },
            new SubsectionType
            {
                Id = id2,
                Created = created2,
                Updated = updated2,
                Name = name2,
                Description = description2,
            },
        };

        #endregion Setup

        var result = SubsectionTypeDtoConverter.ConvertToDtoList(subsectionTypes);

        Assert.That(result, Has.Count.EqualTo(2));

        Assert.Multiple(() =>
        {
            Assert.That(result[0].Id, Is.EqualTo(id1));
            Assert.That(result[0].Created, Is.EqualTo(created1));
            Assert.That(result[0].Updated, Is.EqualTo(updated1));
            Assert.That(result[0].Name, Is.EqualTo(name1));
            Assert.That(result[0].Description, Is.EqualTo(description1));
        });

        Assert.Multiple(() =>
        {
            Assert.That(result[1].Id, Is.EqualTo(id2));
            Assert.That(result[1].Created, Is.EqualTo(created2));
            Assert.That(result[1].Updated, Is.EqualTo(updated2));
            Assert.That(result[1].Name, Is.EqualTo(name2));
            Assert.That(result[1].Description, Is.EqualTo(description2));
        });
    }

    /// <summary>
    /// Tests that <see cref="SubsectionTypeDtoConverter.ConvertToDtoList"/> returns an empty list when there are no models.
    /// </summary>
    [Test]
    public void ConvertToDtoList_ReturnEmptyList_SuccessTest()
    {
        #region Setup

        var subsectionTypes = new List<SubsectionType>();

        #endregion Setup

        var result = SubsectionTypeDtoConverter.ConvertToDtoList(subsectionTypes);

        Assert.That(result, Is.Empty);
    }

    #endregion ConvertToDtoList Tests
}
