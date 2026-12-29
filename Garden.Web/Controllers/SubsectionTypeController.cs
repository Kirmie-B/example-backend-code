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
        var responseDtos = SubsectionTypeDtoConverter.ConvertToDtoList(subsectionTypes);
        return Ok(responseDtos);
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

        var responseDto = SubsectionTypeDtoConverter.ConvertToDto(subsectionType);
        return Ok(responseDto);
    }

    /// <summary>
    /// Create a new subsection type.
    /// </summary>
    /// <param name="requestDto">The request DTO.</param>
    /// <returns>The created subsection type with 201 status.</returns>
    [HttpPost]
    public async Task<ActionResult<SubsectionTypeResponseDto>> CreateAsync(SubsectionTypeRequestDto requestDto)
    {
        var subsectionType = SubsectionTypeDtoConverter.ConvertToModel(requestDto);
        var createdSubsectionType = await _subsectionTypeService.CreateAsync(subsectionType);
        var routeValues = new { id = createdSubsectionType.Id };
        var responseDto = SubsectionTypeDtoConverter.ConvertToDto(createdSubsectionType);
        return CreatedAtAction(nameof(GetByIdAsync), routeValues, responseDto);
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
        var subsectionType = SubsectionTypeDtoConverter.ConvertToModel(requestDto, id);
        var updatedSubsectionType = await _subsectionTypeService.UpdateAsync(subsectionType);
        if (updatedSubsectionType == null)
        {
            return NotFound();
        }

        var responseDto = SubsectionTypeDtoConverter.ConvertToDto(updatedSubsectionType);
        return Ok(responseDto);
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
