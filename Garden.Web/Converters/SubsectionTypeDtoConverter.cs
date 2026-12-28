using Garden.DataTransferObjects;
using Garden.Models;

namespace Garden.Web.Converters;

/// <summary>
/// Class that is responsible for converting between <see cref="SubsectionType"/> models and their DTOs.
/// </summary>
public static class SubsectionTypeDtoConverter
{
    /// <summary>
    /// Converts a <see cref="SubsectionTypeRequestDto"/> to a <see cref="SubsectionType"/> model.
    /// </summary>
    /// <param name="requestDto">The request DTO to convert.</param>
    /// <param name="id">The ID to give the model since it is not taken from the request DTO.</param>
    /// <returns>A <see cref="SubsectionType"/> model.</returns>
    public static SubsectionType ConvertToModel(SubsectionTypeRequestDto requestDto, int id)
    {
        return new SubsectionType
        {
            Id = id,
            Name = requestDto.Name,
            Description = requestDto.Description
        };
    }

    /// <summary>
    /// Converts a <see cref="SubsectionType"/> model to a <see cref="SubsectionTypeResponseDto"/>.
    /// </summary>
    /// <param name="subsectionType">The model to convert.</param>
    /// <returns>A <see cref="SubsectionTypeResponseDto"/> object.</returns>
    public static SubsectionTypeResponseDto ConvertToDto(SubsectionType subsectionType)
    {
        return new SubsectionTypeResponseDto
        {
            Id = subsectionType.Id,
            Name = subsectionType.Name,
            Description = subsectionType.Description,
            Created = subsectionType.Created,
            Updated = subsectionType.Updated
        };
    }

    /// <summary>
    /// Converts a list of <see cref="SubsectionType"/> models to a list of <see cref="SubsectionTypeResponseDto"/> objects.
    /// </summary>
    /// <param name="subsectionTypes">The list of models to convert.</param>
    /// <returns>A list of <see cref="SubsectionTypeResponseDto"/> objects.</returns>
    public static List<SubsectionTypeResponseDto> ConvertToDtoList(List<SubsectionType> subsectionTypes)
    {
        return subsectionTypes.Select(ConvertToDto).ToList();
    }
}
