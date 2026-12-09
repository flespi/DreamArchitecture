using CleanArchitecture.Infrastructure.Data.ValueGeneration;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CleanArchitecture.Infrastructure.Data;

public static class PropertyBuilderExtensions
{
    public static PropertyBuilder UseGuidV7(this PropertyBuilder builder)
    {
        builder
            .HasValueGenerator<ChronologicalGuidValueGenerator>()
            .ValueGeneratedOnAdd();

        return builder;
    }
}
