using PokemonModule.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace PokemonModule.Services;

public interface IPokemonService
{
    Task<Pokemon> GetPokemon(int id, CancellationToken cancellationToken);
}
