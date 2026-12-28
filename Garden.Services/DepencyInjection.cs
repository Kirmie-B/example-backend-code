using Garden.Repositories;
using Garden.Repositories.Interfaces;
using Garden.Services.Interfaces;
using Microsoft.Extensions.DependencyInjection;

namespace Garden.Services;

public static class DependencyInjection
{
    public static IServiceCollection AddServices(this IServiceCollection services)
    {
        // Add repositories
        services.AddScoped<IGardenPlotRepository, GardenPlotRepository>();
        services.AddScoped<ISubsectionRepository, SubsectionRepository>();
        services.AddScoped<ISubsectionTypeRepository, SubsectionTypeRepository>();

        // Add services
        services.AddScoped<IPlantTypeService, PlantTypeService>();
        services.AddScoped<IGardenPlotService, GardenPlotService>();
        services.AddScoped<ISubsectionService, SubsectionService>();
        services.AddScoped<ISubsectionTypeService, SubsectionTypeService>();
        
        return services;
    }
}
