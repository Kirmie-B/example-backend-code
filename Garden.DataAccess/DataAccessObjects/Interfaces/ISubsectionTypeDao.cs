using Garden.Models;
using System.Data;

namespace Garden.DataAccess.DataAccessObjects.Interfaces;

/// <summary>
/// Interface for the <see cref="SubsectionTypeDao"/> class.
/// </summary>
public interface ISubsectionTypeDao
{
    /// <summary>
    /// Get all subsection types from the database.
    /// </summary>
    /// <param name="dbTransaction">The database transaction to use for this call.</param>
    /// <returns>A list containing all of the subsection types.</returns>
    Task<List<SubsectionType>> GetAllAsync(IDbTransaction dbTransaction);

    /// <summary>
    /// Get a subsection type by its ID.
    /// </summary>
    /// <param name="id">The ID of the subsection type to retrieve.</param>
    /// <param name="dbTransaction">The database transaction to use for this call.</param>
    /// <returns>The subsection type if found, otherwise null.</returns>
    Task<SubsectionType?> GetByIdAsync(int id, IDbTransaction dbTransaction);

    /// <summary>
    /// Create a new subsection type in the database.
    /// </summary>
    /// <param name="subsectionType">The subsection type to create.</param>
    /// <param name="dbTransaction">The database transaction to use for this call.</param>
    /// <returns>The newly created subsection type with auto-generated ID and timestamps.</returns>
    Task<SubsectionType> CreateAsync(SubsectionType subsectionType, IDbTransaction dbTransaction);

    /// <summary>
    /// Update an existing subsection type in the database.
    /// </summary>
    /// <param name="subsectionType">The subsection type to update.</param>
    /// <param name="dbTransaction">The database transaction to use for this call.</param>
    /// <returns>True if updated successfully, otherwise false.</returns>
    Task<bool> UpdateAsync(SubsectionType subsectionType, IDbTransaction dbTransaction);

    /// <summary>
    /// Delete a subsection type from the database.
    /// </summary>
    /// <param name="id">The ID of the subsection type to delete.</param>
    /// <param name="dbTransaction">The database transaction to use for this call.</param>
    /// <returns>True if deleted successfully, otherwise false.</returns>
    Task<bool> DeleteAsync(int id, IDbTransaction dbTransaction);
}
