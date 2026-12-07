using CleanArchitecture.Infrastructure.Data.Abstractions;
using CleanArchitecture.Infrastructure.Data.Implementations;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace CleanArchitecture.Infrastructure.Data;

public static class ConnectionStringProviderExtensions
{
    /// <summary>
    /// Registers the provider of the named connection strings of the application.
    /// </summary>
    /// <param name="services">The service collection.</param>
    /// <returns>The service collection.</returns>
    public static IServiceCollection AddConnectionString(this IServiceCollection services)
    {
        services.TryAddScoped<IConnectionStringProvider, ConnectionStringProvider>();

        return services;
    }

    /// <summary>
    /// Registers a connection string under the specified name.
    /// </summary>
    /// <param name="services">The service collection.</param>
    /// <param name="name">The name of the connection string.</param>
    /// <param name="connectionString">The connection string.</param>
    /// <returns>The service collection.</returns>
    public static IServiceCollection AddConnectionString(
        this IServiceCollection services,
        string name,
        string connectionString)
        => services.AddConnectionString(name, _ => connectionString);

    /// <summary>
    /// Registers a connection string under the specified name, resolved by the
    /// specified factory.
    /// </summary>
    /// <param name="services">The service collection.</param>
    /// <param name="name">The name of the connection string.</param>
    /// <param name="factory">The factory that resolves the connection string.</param>
    /// <returns>The service collection.</returns>
    public static IServiceCollection AddConnectionString(
        this IServiceCollection services,
        string name,
        Func<IServiceProvider, string?> factory)
    {
        services.AddConnectionString();

        services.AddKeyedScoped<ConnectionStringEntry>(name, (sp, _) =>
            new ConnectionStringEntry(factory(sp)));

        return services;
    }
}
