using BateuGol.Worker.Application.Repositories;
using Data.Context;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace BateuGol.Worker.Infrastructure.Repositories;

internal class CampeonatoRepository : ICampeonatoRepository
{
    private readonly AppDbContext _dbContext;

    public CampeonatoRepository(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<Temporada?> ObterTemporadaAtualAsync(Guid campeonatoId)
    {
        return await _dbContext
            .Temporadas
            .AsNoTracking()
            .Where(t => t.CampeonatoId == campeonatoId && t.Atual)
            .OrderByDescending(x => x.DataDeCadastro)
            .FirstOrDefaultAsync();
    }

    public async Task<ICollection<Campeonato>> ObterTodosAsNoTrackingAsync()
    {
        return await _dbContext
            .Campeonatos
            .AsNoTracking()
            .ToListAsync();
    }
}