using Domain.Entities;

namespace BateuGol.Worker.Application.Repositories;

public interface IJogoRepository : IGenericRepository<Jogo>
{
    Task<IDictionary<string, Jogo>> ObterPorIdsExternosAsync(IEnumerable<string> ids);
}