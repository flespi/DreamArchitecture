using CleanArchitecture.Infrastructure.Data.ValueConversion;
using Microsoft.EntityFrameworkCore;

namespace CleanArchitecture.Infrastructure.Data;

public static class ModelConfigurationBuilderExtensions
{
    public static ModelConfigurationBuilder UseBigEndianGuid(this ModelConfigurationBuilder builder)
    {
        builder
            .Properties<Guid>()
            .HaveConversion<GuidToBytesConverter>();

        return builder;
    }
}
