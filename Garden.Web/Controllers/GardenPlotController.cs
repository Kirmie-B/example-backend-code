using Microsoft.AspNetCore.Mvc;
using Garden.DataTransferObjects;
using Garden.Services.Interfaces;
using Garden.Web.Converters;

namespace Garden.Web.Controllers;

/// <summary>
/// Controller for garden plot CRUD operations.
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class GardenPlotController : ControllerBase
{
    private readonly IGardenPlotService _gardenPlotService;

    /// <summary>
    /// Constructor.
    /// </summary>
    public GardenPlotController(IGardenPlotService gardenPlotService)
    {
        _gardenPlotService = gardenPlotService;
    }

    /// <summary>
    /// Get all garden plots.
    /// </summary>
    /// <returns>List of all garden plots.</returns>
    [HttpGet]
    public async Task<ActionResult<List<GardenPlotResponseDto>>> GetAllAsync()
    {
        var gardenPlots = await _gardenPlotService.GetAllAsync();
        var responseDtos = GardenPlotDtoConverter.ConvertToDtoList(gardenPlots);
        return Ok(responseDtos);
    }

    /// <summary>
    /// Get a garden plot by ID.
    /// </summary>
    /// <param name="id">The garden plot ID.</param>
    /// <returns>The garden plot or 404 if not found.</returns>
    [HttpGet("{id}")]
    [ActionName(nameof(GetByIdAsync))]
    public async Task<ActionResult<GardenPlotResponseDto>> GetByIdAsync(Guid id)
    {
        var gardenPlot = await _gardenPlotService.GetByIdAsync(id);
        if (gardenPlot == null)
        {
            return NotFound();
        }

        var responseDto = GardenPlotDtoConverter.ConvertToDto(gardenPlot);
        return Ok(responseDto);
    }

    /// <summary>
    /// Create a new garden plot.
    /// </summary>
    /// <param name="requestDto">The request DTO.</param>
    /// <returns>The created garden plot with 201 status.</returns>
    [HttpPost]
    public async Task<ActionResult<GardenPlotResponseDto>> CreateAsync(GardenPlotRequestDto requestDto)
    {
        var gardenPlot = GardenPlotDtoConverter.ConvertToModel(requestDto);
        var createdGardenPlot = await _gardenPlotService.CreateAsync(gardenPlot);
        var routeValues = new { id = createdGardenPlot.Id };
        var responseDto = GardenPlotDtoConverter.ConvertToDto(createdGardenPlot);
        return CreatedAtAction(nameof(GetByIdAsync), routeValues, responseDto);
    }

    /// <summary>
    /// Update an existing garden plot.
    /// </summary>
    /// <param name="id">The garden plot ID.</param>
    /// <param name="requestDto">The request DTO with updated data.</param>
    /// <returns>The updated garden plot or 404 if not found.</returns>
    [HttpPut("{id}")]
    public async Task<ActionResult<GardenPlotResponseDto>> UpdateAsync(Guid id, GardenPlotRequestDto requestDto)
    {
        var gardenPlot = GardenPlotDtoConverter.ConvertToModel(requestDto, id);
        var updatedGardenPlot = await _gardenPlotService.UpdateAsync(gardenPlot);
        if (updatedGardenPlot == null)
        {
            return NotFound();
        }

        var responseDto = GardenPlotDtoConverter.ConvertToDto(updatedGardenPlot);
        return Ok(responseDto);
    }

    /// <summary>
    /// Delete a garden plot along with all of the subsections that belong to it.
    /// </summary>
    /// <param name="id">The garden plot ID.</param>
    /// <returns>NoContent on success, NotFound if not found.</returns>
    [HttpDelete("{id}")]
    public async Task<ActionResult> DeleteAsync(Guid id)
    {
        var isDeleted = await _gardenPlotService.DeleteAsync(id);
        if (!isDeleted)
        {
            return NotFound();
        }

        return NoContent();
    }
}
