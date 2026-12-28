using Microsoft.Extensions.DependencyInjection;
using Garden.DataAccess.DataAccessObjects;
using Garden.DataAccess.DataAccessObjects.Interfaces;

namespace Garden.DataAccess;

public static class DependencyInjection
{
    public static IServiceCollection AddDataAccessObjects(this IServiceCollection services)
    {
        services.AddScoped<IDapperWrapper, DapperWrapper>();

        // Add data acces objects
        services.AddScoped<IPlantTypeDao, PlantTypeDao>();
        services.AddScoped<IGardenPlotDao, GardenPlotDao>();
        services.AddScoped<ISubsectionDao, SubsectionDao>();
        services.AddScoped<ISubsectionTypeDao, SubsectionTypeDao>();
        
        return services;
    }
}