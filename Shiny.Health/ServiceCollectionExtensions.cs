using System.Diagnostics.CodeAnalysis;
using Microsoft.Extensions.DependencyInjection;

namespace Shiny;


/// <summary>
/// Dependency-injection extensions for registering Shiny.Health.
/// </summary>
public static class HealthServiceCollectionExtensions
{
    /// <summary>
    /// Registers the cross-platform <see cref="Shiny.Health.IHealthService"/> implementation backed by
    /// Apple HealthKit (iOS) and Android Health Connect. On Android it also wires up the activity-result
    /// lifecycle hook used to complete the Health Connect permission flow. No-op on unsupported platforms.
    /// </summary>
    /// <param name="services">The service collection to register into.</param>
    /// <returns>The same <paramref name="services"/> instance for chaining.</returns>
    public static IServiceCollection AddHealthIntegration(this IServiceCollection services)
    {
#if IOS || ANDROID
        // Shiny 5.0 removed AddShinyService<T>; register the implementation and forward each
        // Shiny interface it implements to the same singleton (IHealthService, plus the Android
        // activity-result lifecycle hook used to complete the Health Connect permission flow).
        services.AddSingleton<Shiny.Health.HealthService>();
        services.AddSingleton<Shiny.Health.IHealthService>(sp => sp.GetRequiredService<Shiny.Health.HealthService>());
#if ANDROID
        services.AddSingleton<Shiny.Hosting.IAndroidLifecycle.IOnActivityResult>(
            sp => sp.GetRequiredService<Shiny.Health.HealthService>()
        );
#endif
#endif
        return services;
    }


    /// <summary>
    /// Registers <see cref="Shiny.Health.IHealthService"/> and a delegate that is called when the data types get new data,
    /// also while the app is closed. The delegate is iOS only and needs the entitlement
    /// com.apple.developer.healthkit.background-delivery. On Android this only registers the health service.
    /// </summary>
    /// <typeparam name="TDelegate">The delegate to call.</typeparam>
    /// <param name="services">The service collection to register into.</param>
    /// <param name="dataTypes">The data types to watch. The app still has to request read access for them.</param>
    /// <returns>The same <paramref name="services"/> instance for chaining.</returns>
    public static IServiceCollection AddHealthIntegration<[DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicConstructors | DynamicallyAccessedMemberTypes.Interfaces)] TDelegate>(
        this IServiceCollection services,
        params Shiny.Health.DataType[] dataTypes
    ) where TDelegate : class, Shiny.Health.IHealthDelegate
    {
        services.AddHealthIntegration();
#if IOS
        services.AddSingletonAsImplementedInterfaces<TDelegate>();
        services.AddSingleton(new Shiny.Health.HealthDelegateTypes(dataTypes));
        services.AddSingleton<IShinyStartupTask>(sp => sp.GetRequiredService<Shiny.Health.HealthService>());
#endif
        return services;
    }
}
