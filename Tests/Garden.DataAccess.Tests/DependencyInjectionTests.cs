using Garden.DataAccess.DataAccessObjects;
using Garden.DataAccess.DataAccessObjects.Interfaces;
using Microsoft.Extensions.DependencyInjection;

namespace Garden.DataAccess.Tests;

/// <summary>
/// Class containing unit tests for the <see cref="DependencyInjection"/> class.
/// </summary>
[TestFixture]
public class DependencyInjectionTests
{
    #region AddDataAccessObjects Tests

    /// <summary>
    /// Tests that <see cref="DependencyInjection.AddDataAccessObjects"/> registers the Dapper wrapper and every DAO that is used.
    /// </summary>
    [Test]
    public void AddDataAccessObjects_RegistersAllDataAccessObjects_SuccessTest()
    {
        #region Setup

        var services = new ServiceCollection();

        var expectedRegistrations = new List<(Type, Type?, ServiceLifetime)>
        {
            (typeof(IDapperWrapper), typeof(DapperWrapper), ServiceLifetime.Scoped),
            (typeof(IPlantTypeDao), typeof(PlantTypeDao), ServiceLifetime.Scoped),
            (typeof(IGardenPlotDao), typeof(GardenPlotDao), ServiceLifetime.Scoped),
            (typeof(ISubsectionDao), typeof(SubsectionDao), ServiceLifetime.Scoped),
            (typeof(ISubsectionTypeDao), typeof(SubsectionTypeDao), ServiceLifetime.Scoped),
        };

        #endregion Setup

        var result = services.AddDataAccessObjects();

        var registrations = result.Select(descriptor => (descriptor.ServiceType, descriptor.ImplementationType, descriptor.Lifetime));
        Assert.That(registrations, Is.EquivalentTo(expectedRegistrations));
    }

    #endregion AddDataAccessObjects Tests
}
