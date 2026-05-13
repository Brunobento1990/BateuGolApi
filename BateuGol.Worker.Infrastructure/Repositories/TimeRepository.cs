using BateuGol.Worker.Application.Repositories;
using Data.Context;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace BateuGol.Worker.Infrastructure.Repositories;

internal class TimeRepository : GenericRepository<Time>, ITimeRepository
{
    public TimeRepository(AppDbContext appDbContext) : base(appDbContext)
    {
    }

    public async Task<Time?> ObterPorIdExternoAsync(string idExterno)
    {
        return await AppDbContext
            .Times
            .AsNoTracking()
            .OrderByDescending(x => x.DataDeCadastro)
            .FirstOrDefaultAsync(x => x.IdExterno == idExterno);
    }

    public async Task<IDictionary<string, Time>> ObterPorIdsExternosAsync(IEnumerable<string> ids)
    {
        return await AppDbContext
            .Times
            .Where(x => ids.Contains(x.IdExterno))
            .ToDictionaryAsync(x => x.IdExterno!);
    }
}