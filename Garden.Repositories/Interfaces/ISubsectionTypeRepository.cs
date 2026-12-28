using System.Data;
using Garden.Models;

namespace Garden.Repositories.Interfaces;

/// <summary>
/// Repository interface for subsection type data access.
/// </summary>
public interface ISubsectionTypeRepository
{
    /// <summary>
    /// Get all subsection types.
    /// </summary>
    /// <param name="dbTransaction">The database transaction to use.</param>
    /// <returns>A list of all subsection types.</returns>
    Task<List<SubsectionType>> GetAllAsync(IDbTransaction dbTransaction);

    /// <summary>
    /// Get a subsection type by ID.
    /// </summary>
    /// <param name="id">The subsection type ID.</param>
    /// <param name="dbTransaction">The database transaction to use.</param>
    /// <returns>The subsection type or null if not found.</returns>
    Task<SubsectionType?> GetByIdAsync(int id, IDbTransaction dbTransaction);

    /// <summary>
    /// Create a new subsection type.
    /// </summary>
    /// <param name="subsectionType">The subsection type to create.</param>
    /// <param name="dbTransaction">The database transaction to use.</param>
    /// <returns>The created subsection type with generated ID and timestamps.</returns>
    Task<SubsectionType> CreateAsync(SubsectionType subsectionType, IDbTransaction dbTransaction);

    /// <summary>
    /// Update an existing subsection type.
    /// </summary>
    /// <param name="subsectionType">The updated subsection type.</param>
    /// <param name="dbTransaction">The database transaction to use.</param>
    /// <returns>True if updated successfully, false otherwise.</returns>
    Task<bool> UpdateAsync(SubsectionType subsectionType, IDbTransaction dbTransaction);

    /// <summary>
    /// Delete a subsection type.
    /// </summary>
    /// <param name="id">The subsection type ID.</param>
    /// <param name="dbTransaction">The database transaction to use.</param>
    /// <returns>True if deleted successfully, false otherwise.</returns>
    Task<bool> DeleteAsync(int id, IDbTransaction dbTransaction);
}
