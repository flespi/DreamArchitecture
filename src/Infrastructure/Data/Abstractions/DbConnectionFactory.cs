using System.Data.Common;

namespace CleanArchitecture.Infrastructure.Data.Abstractions;

/// <summary>
/// Creates a database connection.
/// </summary>
/// <returns>The created connection.</returns>
public delegate DbConnection DbConnectionFactory();
