using CleanArchitecture.Infrastructure.Data.Implementations;

namespace CleanArchitecture.Infrastructure.Data;

public class Database : EFDatabase
{
    public Database(ApplicationDbContext dbContext)
        : base(dbContext.Database)
    {
    }
}
