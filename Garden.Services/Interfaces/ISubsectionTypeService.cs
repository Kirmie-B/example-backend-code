using Garden.Models;

namespace Garden.Services.Interfaces;

/// <summary>
/// Service interface for subsection type business operations.
/// </summary>
public interface ISubsectionTypeService
{
    /// <summary>
    /// Get all subsection types.
    /// </summary>
    /// <returns>A list of all subsection types.</returns>
    Task<List<SubsectionType>> GetAllAsync();

    /// <summary>
    /// Get a subsection type by ID.
    /// </summary>
    /// <param name="id">The ID of the subsection type to look for.</param>
    /// <returns>The subsection type or null if not found.</returns>
    Task<SubsectionType?> GetByIdAsync(int id);

    /// <summary>
    /// Create a new subsection type.
    /// </summary>
    /// <param name="subsectionType">The subsection type to create.</param>
    /// <returns>The created subsection type including its timestamps.</returns>
    Task<SubsectionType> CreateAsync(SubsectionType subsectionType);

    /// <summary>
    /// Update an existing subsection type.
    /// </summary>
    /// <param name="subsectionType">The subsection type containing the updated data.</param>
    /// <returns>The updated subsection type or null if it does not exist.</returns>
    Task<SubsectionType?> UpdateAsync(SubsectionType subsectionType);

    /// <summary>
    /// Delete a subsection type.
    /// </summary>
    /// <param name="id">The ID of the subsection type to delete.</param>
    /// <returns>True if deleted successfully, false otherwise.</returns>
    Task<bool> DeleteAsync(int id);
}
