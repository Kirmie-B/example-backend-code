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
        return Ok(SubsectionDtoConverter.ConvertToDtoList(subsections));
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

        return Ok(SubsectionDtoConverter.ConvertToDto(subsection));
    }

    /// <summary>
    /// Create a new subsection.
    /// </summary>
    /// <param name="subsection">The request DTO.</param>
    /// <returns>The created subsection with 201 status.</returns>
    [HttpPost]
    public async Task<ActionResult<SubsectionResponseDto>> CreateAsync(SubsectionRequestDto subsection)
    {
        if (!Guid.TryParse(subsection.GardenPlotIdPreferred, out var gardenPlotId))
            return BadRequest("The garden plot ID must be a valid GUID.");

        var created = await _subsectionService.CreateAsync(SubsectionDtoConverter.ConvertToModel(subsection, subsection.Id ?? Guid.NewGuid(), gardenPlotId));
        return CreatedAtAction(nameof(GetByIdAsync), new { id = created.Id }, SubsectionDtoConverter.ConvertToDto(created));
    }

    /// <summary>
    /// Update an existing subsection.
    /// </summary>
    /// <param name="id">The subsection ID.</param>
    /// <param name="subsection">The request DTO with updated data.</param>
    /// <returns>The updated subsection or 404 if not found.</returns>
    [HttpPut("{id}")]
    public async Task<ActionResult<SubsectionResponseDto>> UpdateAsync(Guid id, SubsectionRequestDto subsection)
    {
        if (subsection.Id != id)
        {
            return BadRequest("ID mismatch.");
        }

        if (!Guid.TryParse(subsection.GardenPlotIdPreferred, out var gardenPlotId))
            return BadRequest("The garden plot ID must be a valid GUID.");

        var updated = await _subsectionService.UpdateAsync(SubsectionDtoConverter.ConvertToModel(subsection, id, gardenPlotId));
        if (updated == null)
        {
            return NotFound();
        }

        return Ok(SubsectionDtoConverter.ConvertToDto(updated));
    }

    /// <summary>
    /// Delete a subsection.
    /// </summary>
    /// <param name="id">The subsection ID.</param>
    /// <returns>NoContent on success, NotFound if not found.</returns>
    [HttpDelete("{id}")]
    public async Task<ActionResult> DeleteAsync(Guid id)
    {
        var deleted = await _subsectionService.DeleteAsync(id);
        if (!deleted)
        {
            return NotFound();
        }

        return NoContent();
    }
}
