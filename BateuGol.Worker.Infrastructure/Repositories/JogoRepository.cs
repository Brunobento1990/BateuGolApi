using BateuGol.Worker.Application.Repositories;
using Data.Context;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace BateuGol.Worker.Infrastructure.Repositories;

internal class JogoRepository : GenericRepository<Jogo>, IJogoRepository
{
    public JogoRepository(AppDbContext appDbContext) : base(appDbContext)
    {
    }

    public async Task<IDictionary<string, Jogo>> ObterPorIdsExternosAsync(IEnumerable<string> ids)
    {
        return await AppDbContext
            .Jogos
            .Where(x => ids.Contains(x.IdExterno) && x.IdExterno != null)
            .ToDictionaryAsync(x => x.IdExterno!);
    }
}