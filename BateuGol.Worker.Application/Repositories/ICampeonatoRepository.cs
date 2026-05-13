using Domain.Entities;

namespace BateuGol.Worker.Application.Repositories;

public interface ICampeonatoRepository
{
    Task<ICollection<Campeonato>> ObterTodosAsNoTrackingAsync();
    Task<Temporada?> ObterTemporadaAtualAsync(Guid campeonatoId);
}