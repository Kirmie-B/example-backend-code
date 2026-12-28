using Garden.DataTransferObjects;
using Garden.Models;

namespace Garden.Web.Converters;

/// <summary>
/// Class that is responsible for converting between <see cref="SubsectionType"/> models and their DTOs.
/// </summary>
public static class SubsectionTypeDtoConverter
{
    /// <summary>
    /// Converts a <see cref="SubsectionTypeRequestDto"/> to a <see cref="SubsectionType"/> model for a new item. The ID is not set because the database generates it.
    /// </summary>
    /// <param name="requestDto">The request DTO to convert.</param>
    /// <returns>A <see cref="SubsectionType"/> model.</returns>
    public static SubsectionType ConvertToModel(SubsectionTypeRequestDto requestDto)
    {
        return new SubsectionType
        {
            Name = requestDto.Name,
            Description = requestDto.Description
        };
    }

    /// <summary>
    /// Converts a <see cref="SubsectionTypeRequestDto"/> to a <see cref="SubsectionType"/> model for an item that already exists.
    /// </summary>
    /// <param name="requestDto">The request DTO to convert.</param>
    /// <param name="existingId">The ID of the existing item that is being changed.</param>
    /// <returns>A <see cref="SubsectionType"/> model.</returns>
    public static SubsectionType ConvertToModel(SubsectionTypeRequestDto requestDto, int existingId)
    {
        var model = ConvertToModel(requestDto);
        model.Id = existingId;

        return model;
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
