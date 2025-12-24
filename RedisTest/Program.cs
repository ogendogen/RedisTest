
using PokemonModule;
using PokemonModule.Services;
using Scalar.AspNetCore;

namespace RedisTest;

public class Program
{
    public static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        // Add services to the container.

        builder.Services.AddControllers();
        // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
        builder.Services.AddOpenApi();
        builder.Services.AddDistributedCache(builder.Configuration); //https://dev.to/lukesilva/how-to-use-redis-in-a-net-solution-2e8k
        builder.Services.AddHttpClient<IPokemonService, PokemonService>();
        builder.Services.AddScoped(typeof(ICacheService<>), typeof(PokemonCacheService<>));

        var app = builder.Build();

        // Configure the HTTP request pipeline.
        if (app.Environment.IsDevelopment())
        {
            app.MapOpenApi();
            app.MapScalarApiReference(options =>
            {
                options.ForceThemeMode = ThemeMode.Dark;
            }); // Adds Scalar UI at /scalar/v1
        }

        app.UseHttpsRedirection();

        app.UseAuthorization();


        app.MapControllers();

        app.Run();
    }
}
