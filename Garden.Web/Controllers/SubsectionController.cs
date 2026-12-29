using Microsoft.AspNetCore.Mvc;
using Garden.DataTransferObjects;
using Garden.Services.Interfaces;
using Garden.Web.Converters;

namespace Garden.Web.Controllers;

/// <summary>
/// Controller for subsection CRUD operations.
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class SubsectionController : ControllerBase
{
    private readonly ISubsectionService _subsectionService;

    /// <summary>
    /// Constructor.
    /// </summary>
    public SubsectionController(ISubsectionService subsectionService)
    {
        _subsectionService = subsectionService;
    }

    /// <summary>
    /// Get all subsections.
    /// </summary>
    /// <returns>List of all subsections.</returns>
    [HttpGet]
    public async Task<ActionResult<List<SubsectionResponseDto>>> GetAllAsync()
    {
        var subsections = await _subsectionService.GetAllAsync();
        var responseDtos = SubsectionDtoConverter.ConvertToDtoList(subsections);
        return Ok(responseDtos);
    }

    /// <summary>
    /// Get a subsection by ID.
    /// </summary>
    /// <param name="id">The subsection ID.</param>
    /// <returns>The subsection or 404 if not found.</returns>
    [HttpGet("{id}")]
    [ActionName(nameof(GetByIdAsync))]
    public async Task<ActionResult<SubsectionResponseDto>> GetByIdAsync(Guid id)
    {
        var subsection = await _subsectionService.GetByIdAsync(id);
        if (subsection == null)
        {
            return NotFound();
        }

        var responseDto = SubsectionDtoConverter.ConvertToDto(subsection);
        return Ok(responseDto);
    }

    /// <summary>
    /// Create a new subsection.
    /// </summary>
    /// <param name="requestDto">The request DTO.</param>
    /// <returns>The created subsection with 201 status.</returns>
    [HttpPost]
    public async Task<ActionResult<SubsectionResponseDto>> CreateAsync(SubsectionRequestDto requestDto)
    {
        if (!Guid.TryParse(requestDto.GardenPlotIdPreferred, out var gardenPlotId))
            return BadRequest("The garden plot ID must be a valid GUID.");

        var subsection = SubsectionDtoConverter.ConvertToModel(requestDto, gardenPlotId);
        var createdSubsection = await _subsectionService.CreateAsync(subsection);
        var routeValues = new { id = createdSubsection.Id };
        var responseDto = SubsectionDtoConverter.ConvertToDto(createdSubsection);
        return CreatedAtAction(nameof(GetByIdAsync), routeValues, responseDto);
    }

    /// <summary>
    /// Update an existing subsection.
    /// </summary>
    /// <param name="id">The subsection ID.</param>
    /// <param name="requestDto">The request DTO with updated data.</param>
    /// <returns>The updated subsection or 404 if not found.</returns>
    [HttpPut("{id}")]
    public async Task<ActionResult<SubsectionResponseDto>> UpdateAsync(Guid id, SubsectionRequestDto requestDto)
    {
        if (!Guid.TryParse(requestDto.GardenPlotIdPreferred, out var gardenPlotId))
            return BadRequest("The garden plot ID must be a valid GUID.");

        var subsection = SubsectionDtoConverter.ConvertToModel(requestDto, gardenPlotId, existingId: id);
        var updatedSubsection = await _subsectionService.UpdateAsync(subsection);
        if (updatedSubsection == null)
        {
            return NotFound();
        }

        var responseDto = SubsectionDtoConverter.ConvertToDto(updatedSubsection);
        return Ok(responseDto);
    }

    /// <summary>
    /// Delete a subsection.
    /// </summary>
    /// <param name="id">The subsection ID.</param>
    /// <returns>NoContent on success, NotFound if not found.</returns>
    [HttpDelete("{id}")]
    public async Task<ActionResult> DeleteAsync(Guid id)
    {
        var isDeleted = await _subsectionService.DeleteAsync(id);
        if (!isDeleted)
        {
            return NotFound();
        }

        return NoContent();
    }
}
