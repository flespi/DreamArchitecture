namespace CleanArchitecture.Infrastructure.Data.Abstractions;

/// <summary>
/// Represents a connection string of the application.
/// </summary>
public class ConnectionStringEntry(string? value)
{
    /// <summary>
    /// Gets the value of the connection string.
    /// </summary>
    public string? Value { get; } = value;
}
