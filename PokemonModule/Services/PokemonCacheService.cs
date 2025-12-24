using Microsoft.Extensions.Caching.Distributed;
using PokemonModule.Models;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;

namespace PokemonModule.Services;

public class PokemonCacheService<T> : ICacheService<Pokemon>
{
    private readonly IDistributedCache _distributedCache;
    private readonly DistributedCacheEntryOptions _options;
    private const string Prefix = "pokemon_";

    public PokemonCacheService(IDistributedCache distributedCache)
    {
        _distributedCache = distributedCache;
        _options = new DistributedCacheEntryOptions
        {
            AbsoluteExpirationRelativeToNow = TimeSpan.FromSeconds(120),
            SlidingExpiration = TimeSpan.FromSeconds(60)
        };
    }

    public async Task<Pokemon> Get(int id, CancellationToken cancellationToken)
    {
        var key = Prefix + id;
        var cache = await _distributedCache.GetStringAsync(key, cancellationToken);
        if (cache is null)
        {
            return null!;
        }

        return JsonSerializer.Deserialize<Pokemon>(cache)!;
    }

    public async Task Set(Pokemon content, CancellationToken cancellationToken)
    {
        var key = Prefix + content.Id;
        var pokemon = JsonSerializer.Serialize(content);
        await _distributedCache.SetStringAsync(key, pokemon, _options, cancellationToken);
    }
}
