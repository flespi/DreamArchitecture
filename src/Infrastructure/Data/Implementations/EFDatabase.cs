using CleanArchitecture.Application.Common.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;

namespace CleanArchitecture.Infrastructure.Data.Implementations;

/// <summary>
/// Provides transactional operations over a relational or in-memory <see cref="DbContext"/>.
/// </summary>
public class EFDatabase : IDatabase
{
    public DatabaseFacade Database { get; }

    public EFDatabase(DatabaseFacade database)
    {
        Database = database;
    }

    /// <inheritdoc/>
    public virtual async Task<ITransaction> BeginTransactionAsync(CancellationToken cancellationToken = default)
    {
        if (Database.IsRelational())
        {
            var transaction = await Database.BeginTransactionAsync(cancellationToken);
            return new EFTransaction(transaction);
        }
        else
        {
            return new FakeTransaction();
        }
    }
}
