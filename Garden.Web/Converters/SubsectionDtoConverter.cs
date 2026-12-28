using Garden.DataTransferObjects;
using Garden.Models;

namespace Garden.Web.Converters;

/// <summary>
/// Class that is responsible for converting between <see cref="Subsection"/> models and their DTOs.
/// </summary>
public static class SubsectionDtoConverter
{
    /// <summary>
    /// Converts a <see cref="SubsectionRequestDto"/> to a <see cref="Subsection"/> model.
    /// </summary>
    /// <param name="requestDto">The request DTO to convert.</param>
    /// <param name="id">The ID to give the model since it is not taken from the request DTO.</param>
    /// <param name="gardenPlotId">The parsed ID of the garden plot that the subsection belongs to.</param>
    /// <returns>A <see cref="Subsection"/> model.</returns>
    public static Subsection ConvertToModel(SubsectionRequestDto requestDto, Guid id, Guid gardenPlotId)
    {
        return new Subsection
        {
            Id = id,
            GardenPlotIdPreferred = gardenPlotId,
            SubsectionTypeId = requestDto.SubsectionTypeId,
            Name = requestDto.Name,
            Geometry = requestDto.Geometry,
            AreaSqFt = requestDto.AreaSqft,
            Notes = requestDto.Notes,
            Description = requestDto.Description
        };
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
            AreaSqft = subsection.AreaSqFt,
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
