namespace CleanArchitecture.Infrastructure.Data.Abstractions;

/// <summary>
/// Provides access to the named connection strings of the application.
/// </summary>
public interface IConnectionStringProvider
{
    /// <summary>
    /// Returns the connection string registered under the specified name. Every
    /// connection string is resolved from the service provider of the current scope.
    /// </summary>
    /// <param name="name">The name of the connection string.</param>
    /// <returns>The connection string.</returns>
    string? GetConnectionString(string name);
}
