using Moq;
using System.Text.Json;

namespace Garden.DataAccess.Tests;

/// <summary>
/// Helper for checking the parameters that a DAO gives to <see cref="IDapperWrapper"/>.
/// </summary>
internal static class DapperParameters
{
    /// <summary>
    /// Matches the anonymous object that is given to Dapper. Anonymous types from different assemblies are never equal, so their JSON is
    /// compared instead. A missing or an extra property will not match.
    /// </summary>
    /// <param name="expectedParameters">An anonymous object with the same properties, in the same order, as the one the DAO uses.</param>
    /// <returns>A placeholder that Moq replaces with the matcher.</returns>
    public static object Matching(object expectedParameters)
    {
        var expectedJson = JsonSerializer.Serialize(expectedParameters);

        return It.Is<object>(parameters => JsonSerializer.Serialize(parameters) == expectedJson);
    }
}
