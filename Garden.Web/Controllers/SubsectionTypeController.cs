using Microsoft.AspNetCore.Mvc;
using Garden.DataTransferObjects;
using Garden.Services.Interfaces;
using Garden.Web.Converters;

namespace Garden.Web.Controllers;

/// <summary>
/// Controller for subsection type CRUD operations.
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class SubsectionTypeController : ControllerBase
{
    private readonly ISubsectionTypeService _subsectionTypeService;

    /// <summary>
    /// Constructor.
    /// </summary>
    public SubsectionTypeController(ISubsectionTypeService subsectionTypeService)
    {
        _subsectionTypeService = subsectionTypeService;
    }

    /// <summary>
    /// Get all subsection types.
    /// </summary>
    /// <returns>List of all subsection types.</returns>
    [HttpGet]
    public async Task<ActionResult<List<SubsectionTypeResponseDto>>> GetAllAsync()
    {
        var subsectionTypes = await _subsectionTypeService.GetAllAsync();
        return Ok(SubsectionTypeDtoConverter.ConvertToDtoList(subsectionTypes));
    }

    /// <summary>
    /// Get a subsection type by ID.
    /// </summary>
    /// <param name="id">The subsection type ID.</param>
    /// <returns>The subsection type or 404 if not found.</returns>
    [HttpGet("{id}")]
    [ActionName(nameof(GetByIdAsync))]
    public async Task<ActionResult<SubsectionTypeResponseDto>> GetByIdAsync(int id)
    {
        var subsectionType = await _subsectionTypeService.GetByIdAsync(id);
        if (subsectionType == null)
        {
            return NotFound();
        }

        return Ok(SubsectionTypeDtoConverter.ConvertToDto(subsectionType));
    }

    /// <summary>
    /// Create a new subsection type.
    /// </summary>
    /// <param name="requestDto">The request DTO.</param>
    /// <returns>The created subsection type with 201 status.</returns>
    [HttpPost]
    public async Task<ActionResult<SubsectionTypeResponseDto>> CreateAsync(SubsectionTypeRequestDto requestDto)
    {
        var createdSubsectionType = await _subsectionTypeService.CreateAsync(SubsectionTypeDtoConverter.ConvertToModel(requestDto));
        return CreatedAtAction(nameof(GetByIdAsync), new { id = createdSubsectionType.Id }, SubsectionTypeDtoConverter.ConvertToDto(createdSubsectionType));
    }

    /// <summary>
    /// Update an existing subsection type.
    /// </summary>
    /// <param name="id">The subsection type ID.</param>
    /// <param name="requestDto">The request DTO with updated data.</param>
    /// <returns>The updated subsection type or 404 if not found.</returns>
    [HttpPut("{id}")]
    public async Task<ActionResult<SubsectionTypeResponseDto>> UpdateAsync(int id, SubsectionTypeRequestDto requestDto)
    {
        var updatedSubsectionType = await _subsectionTypeService.UpdateAsync(SubsectionTypeDtoConverter.ConvertToModel(requestDto, id));
        if (updatedSubsectionType == null)
        {
            return NotFound();
        }

        return Ok(SubsectionTypeDtoConverter.ConvertToDto(updatedSubsectionType));
    }

    /// <summary>
    /// Delete a subsection type.
    /// </summary>
    /// <param name="id">The subsection type ID.</param>
    /// <returns>NoContent on success, NotFound if not found.</returns>
    [HttpDelete("{id}")]
    public async Task<ActionResult> DeleteAsync(int id)
    {
        var isDeleted = await _subsectionTypeService.DeleteAsync(id);
        if (!isDeleted)
        {
            return NotFound();
        }

        return NoContent();
    }
}
