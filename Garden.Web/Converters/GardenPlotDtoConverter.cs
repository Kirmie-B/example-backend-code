using Garden.DataTransferObjects;
using Garden.Models;

namespace Garden.Web.Converters;

/// <summary>
/// Class that is responsible for converting between <see cref="GardenPlot"/> models and their DTOs.
/// </summary>
public static class GardenPlotDtoConverter
{
    /// <summary>
    /// Converts a <see cref="GardenPlotRequestDto"/> to a <see cref="GardenPlot"/> model.
    /// </summary>
    /// <param name="requestDto">The request DTO to convert.</param>
    /// <param name="id">The ID to give the model since it is not taken from the request DTO.</param>
    /// <returns>A <see cref="GardenPlot"/> model.</returns>
    public static GardenPlot ConvertToModel(GardenPlotRequestDto requestDto, Guid id)
    {
        return new GardenPlot
        {
            Id = id,
            Name = requestDto.Name,
            TotalAreaSqft = requestDto.TotalAreaSqft,
            TrueNorthDegrees = requestDto.TrueNorthDegrees,
            Latitude = requestDto.Latitude,
            Longitude = requestDto.Longitude,
            Notes = requestDto.Notes,
            Description = requestDto.Description
        };
    }

    /// <summary>
    /// Converts a <see cref="GardenPlot"/> model to a <see cref="GardenPlotResponseDto"/>.
    /// </summary>
    /// <param name="gardenPlot">The model to convert.</param>
    /// <returns>A <see cref="GardenPlotResponseDto"/> object.</returns>
    public static GardenPlotResponseDto ConvertToDto(GardenPlot gardenPlot)
    {
        return new GardenPlotResponseDto
        {
            Id = gardenPlot.Id,
            Name = gardenPlot.Name,
            TotalAreaSqft = gardenPlot.TotalAreaSqft,
            TrueNorthDegrees = gardenPlot.TrueNorthDegrees,
            Latitude = gardenPlot.Latitude,
            Longitude = gardenPlot.Longitude,
            Notes = gardenPlot.Notes,
            Description = gardenPlot.Description,
            Created = gardenPlot.Created,
            Updated = gardenPlot.Updated
        };
    }

    /// <summary>
    /// Converts a list of <see cref="GardenPlot"/> models to a list of <see cref="GardenPlotResponseDto"/> objects.
    /// </summary>
    /// <param name="gardenPlots">The list of models to convert.</param>
    /// <returns>A list of <see cref="GardenPlotResponseDto"/> objects.</returns>
    public static List<GardenPlotResponseDto> ConvertToDtoList(List<GardenPlot> gardenPlots)
    {
        return gardenPlots.Select(ConvertToDto).ToList();
    }
}
