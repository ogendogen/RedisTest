using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace PokemonModule;

public static class DistributedCacheExtension
{
    public static IServiceCollection AddDistributedCache(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddDistributedRedisCache(options =>
        {
            options.Configuration =
                configuration["Redis:ConnectionString"];
            options.InstanceName =
                configuration["Redis:InstanceName"];
        });
        return services;
    }
}
