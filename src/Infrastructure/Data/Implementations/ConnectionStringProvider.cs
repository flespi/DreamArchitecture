using CleanArchitecture.Infrastructure.Data.Abstractions;
using Microsoft.Extensions.DependencyInjection;

namespace CleanArchitecture.Infrastructure.Data.Implementations;

/// <summary>
/// Provides access to the named connection strings of the application. Every
/// connection string is a keyed <see cref="ConnectionStringEntry"/> resolved
/// from the service provider of the current scope.
/// </summary>
public class ConnectionStringProvider(IServiceProvider serviceProvider) : IConnectionStringProvider
{
    /// <inheritdoc/>
    public string? GetConnectionString(string name)
        => serviceProvider.GetKeyedService<ConnectionStringEntry>(name)?.Value;
}
