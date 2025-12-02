using GarageDI.Services;

namespace GarageDI.Extensions;

/// <summary>
/// Extension methods for IServiceCollection to register garage services.
/// </summary>
public static class ServiceCollectionExtensions
{
    /// <summary>
    /// Registers all garage-related services for dependency injection.
    /// </summary>
    /// <param name="services">The service collection to add to.</param>
    public static void AddGarageServices(this IServiceCollection services)
    {
        services.AddSingleton<GarageManager>();
        services.AddSingleton<IGarage<IVehicle>, InMemoryGarage<IVehicle>>();
        services.AddSingleton<IGarageHandler, GarageHandler>();
        services.AddTransient<IUI, ConsoleUI>();
        services.AddSingleton<IUtil, Util>();
        services.AddSingleton<IVehicleTypeFindService, VehicleTypeFindService>();
        services.AddSingleton<IGaragePersistenceService, GaragePersistenceService>();
    }
}