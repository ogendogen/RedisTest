using System;
using System.Collections.Generic;
using System.Text;

namespace PokemonModule.Services;

public interface ICacheService<T>
{
    Task<T> Get(int id, CancellationToken cancellationToken);
    Task Set(T content, CancellationToken cancellationToken);
}
