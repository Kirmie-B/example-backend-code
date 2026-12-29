using Garden.DataAccess;
using Garden.Repositories;
using Garden.Repositories.Interfaces;
using Garden.Services.Interfaces;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Moq;

namespace Garden.Services.Tests;

/// <summary>
/// Class containing unit tests for the <see cref="DependencyInjection"/> class.
/// </summary>
[TestFixture]
public class DependencyInjectionTests
{
    #region AddServices Tests

    /// <summary>
    /// Tests that <see cref="DependencyInjection.AddServices"/> registers every repository and service.
    /// </summary>
    [Test]
    public void AddServices_RegistersAllRepositoriesAndServices_SuccessTest()
    {
        #region Setup

        var services = new ServiceCollection();

        var expectedRegistrations = new List<(Type, Type?, ServiceLifetime)>
        {
            (typeof(IGardenPlotRepository), typeof(GardenPlotRepository), ServiceLifetime.Scoped),
            (typeof(ISubsectionRepository), typeof(SubsectionRepository), ServiceLifetime.Scoped),
            (typeof(ISubsectionTypeRepository), typeof(SubsectionTypeRepository), ServiceLifetime.Scoped),
            (typeof(IPlantTypeService), typeof(PlantTypeService), ServiceLifetime.Scoped),
            (typeof(IGardenPlotService), typeof(GardenPlotService), ServiceLifetime.Scoped),
            (typeof(ISubsectionService), typeof(SubsectionService), ServiceLifetime.Scoped),
            (typeof(ISubsectionTypeService), typeof(SubsectionTypeService), ServiceLifetime.Scoped),
        };

        #endregion Setup

        var result = services.AddServices();

        var registrations = result.Select(descriptor => (descriptor.ServiceType, descriptor.ImplementationType, descriptor.Lifetime));
        Assert.That(registrations, Is.EquivalentTo(expectedRegistrations));
    }

    /// <summary>
    /// Tests that everything registered by <see cref="DependencyInjection.AddServices"/> has its dependencies available when it is used
    /// with the data access registrations, as the application does.
    /// </summary>
    [Test]
    public void AddServices_AllDependenciesCanBeResolved_SuccessTest()
    {
        #region Setup

        var services = new ServiceCollection();
        var configurationMock = new Mock<IConfiguration>(MockBehavior.Strict);

        // The application framework provides the configuration that the database context needs.
        services.AddSingleton(configurationMock.Object);
        services.AddDataAccessObjects();
        services.AddServices();

        var options = new ServiceProviderOptions { ValidateOnBuild = true, ValidateScopes = true };

        #endregion Setup

        Assert.That(() => services.BuildServiceProvider(options).Dispose(), Throws.Nothing);
    }

    #endregion AddServices Tests
}
