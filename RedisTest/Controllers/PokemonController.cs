using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using PokemonModule.Models;
using PokemonModule.Services;

namespace RedisTest.Controllers;

[Route("api/[controller]")]
[ApiController]
public class PokemonController : ControllerBase
{
    private readonly IPokemonService _pokemonService;
    private readonly ICacheService<Pokemon> _pokemonCacheService;

    public PokemonController(IPokemonService pokemonService, ICacheService<Pokemon> pokemonCacheService)
    {
        _pokemonService = pokemonService;
        _pokemonCacheService = pokemonCacheService;
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> Get(int id, CancellationToken cancellationToken)
    {
        Pokemon pokemon = await _pokemonCacheService.Get(id, cancellationToken);
        if (pokemon is null)
        {
            pokemon = await _pokemonService.GetPokemon(id, cancellationToken);
            await _pokemonCacheService.Set(pokemon, cancellationToken);
        }
        return Ok(pokemon);
    }
}
