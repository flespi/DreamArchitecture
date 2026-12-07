using CleanArchitecture.Application.Common.Identity;
using CleanArchitecture.Application.Common.Processing;
using CleanArchitecture.Application.FunctionalTests.Internal.Services;
using CleanArchitecture.Infrastructure.Data;
using CleanArchitecture.Infrastructure.Data.Abstractions;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace CleanArchitecture.Application.FunctionalTests;

public static class DependencyInjection
{
    public static void AddTestServices(this IServiceCollection services, RegistralOptions registralOptions)
    {
        var configuration = new ConfigurationBuilder().Build();
        services.AddSingleton<IConfiguration>(configuration);

        services.AddLogging();

        services
            .RemoveAllKeyed<ConnectionStringEntry>("CleanArchitectureDb")
            .AddConnectionString("CleanArchitectureDb", _ => registralOptions.Container.GetConnectionString());

        services
            .RemoveAll<IIdentityResolver>()
            .AddSingleton<IIdentityResolver>(registralOptions.IdentityResolver);

        services
            .RemoveAll<IIdempotentRequest>()
            .AddScoped<IIdempotentRequest, IdempotentRequest>();
    }
}
