using Garden.DataTransferObjects;
using Garden.Models;

namespace Garden.Web.Converters;

/// <summary>
/// Class that is responsible for converting between <see cref="Subsection"/> models and their DTOs.
/// </summary>
public static class SubsectionDtoConverter
{
    /// <summary>
    /// Converts a <see cref="SubsectionRequestDto"/> to a <see cref="Subsection"/> model for a new item. The ID is not set because the database generates it.
    /// </summary>
    /// <param name="requestDto">The request DTO to convert.</param>
    /// <param name="gardenPlotId">The parsed ID of the garden plot that the subsection belongs to.</param>
    /// <returns>A <see cref="Subsection"/> model.</returns>
    public static Subsection ConvertToModel(SubsectionRequestDto requestDto, Guid gardenPlotId)
    {
        return new Subsection
        {
            GardenPlotIdPreferred = gardenPlotId,
            SubsectionTypeId = requestDto.SubsectionTypeId,
            Name = requestDto.Name,
            Geometry = requestDto.Geometry,
            AreaSquareFoot = requestDto.AreaSquareFoot,
            Notes = requestDto.Notes,
            Description = requestDto.Description
        };
    }

    /// <summary>
    /// Converts a <see cref="SubsectionRequestDto"/> to a <see cref="Subsection"/> model for an item that already exists.
    /// </summary>
    /// <param name="requestDto">The request DTO to convert.</param>
    /// <param name="gardenPlotId">The parsed ID of the garden plot that the subsection belongs to.</param>
    /// <param name="existingId">The ID of the existing item that is being changed.</param>
    /// <returns>A <see cref="Subsection"/> model.</returns>
    public static Subsection ConvertToModel(SubsectionRequestDto requestDto, Guid gardenPlotId, Guid existingId)
    {
        var model = ConvertToModel(requestDto, gardenPlotId);
        model.Id = existingId;

        return model;
    }

    /// <summary>
    /// Converts a <see cref="Subsection"/> model to a <see cref="SubsectionResponseDto"/>.
    /// </summary>
    /// <param name="subsection">The model to convert.</param>
    /// <returns>A <see cref="SubsectionResponseDto"/> object.</returns>
    public static SubsectionResponseDto ConvertToDto(Subsection subsection)
    {
        return new SubsectionResponseDto
        {
            Id = subsection.Id,
            GardenPlotIdPreferred = subsection.GardenPlotIdPreferred,
            SubsectionTypeId = subsection.SubsectionTypeId,
            Name = subsection.Name,
            Geometry = subsection.Geometry,
            AreaSquareFoot = subsection.AreaSquareFoot,
            Notes = subsection.Notes,
            Description = subsection.Description,
            Created = subsection.Created,
            Updated = subsection.Updated
        };
    }

    /// <summary>
    /// Converts a list of <see cref="Subsection"/> models to a list of <see cref="SubsectionResponseDto"/> objects.
    /// </summary>
    /// <param name="subsections">The list of models to convert.</param>
    /// <returns>A list of <see cref="SubsectionResponseDto"/> objects.</returns>
    public static List<SubsectionResponseDto> ConvertToDtoList(List<Subsection> subsections)
    {
        return subsections.Select(ConvertToDto).ToList();
    }
}
