using System.Data.Common;
using CleanArchitecture.Application.FunctionalTests.Internal.Abstractions;
using CleanArchitecture.Infrastructure.Data;
using CleanArchitecture.Infrastructure.Data.Abstractions;
using DotNet.Testcontainers.Containers;
using Respawn;

namespace CleanArchitecture.Application.FunctionalTests.Internal.Snapshot;

public class DatabaseSnapshotBuilder
{
    private RespawnerOptions? _snapshotOptions;

    public DatabaseSnapshotBuilder WithOptions(RespawnerOptions options)
    {
        _snapshotOptions = options;
        return this;
    }

    public IAsyncEcoLifetime Build(DbConnectionFactory connectionFactory)
    {
        ArgumentNullException.ThrowIfNull(connectionFactory);

        return new DatabaseSnapshot(connectionFactory, _snapshotOptions);
    }

    public IAsyncEcoLifetime Build(IDatabaseContainer container, DbProviderFactory providerFactory)
    {
        ArgumentNullException.ThrowIfNull(container);
        ArgumentNullException.ThrowIfNull(providerFactory);

        return new DatabaseSnapshot(CreateConnection, _snapshotOptions);

        DbConnection CreateConnection()
        {
            var connectionString = container.GetConnectionString();
            return providerFactory.CreateConnection(connectionString)!;
        }
    }
}
