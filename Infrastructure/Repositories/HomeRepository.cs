using Data.Context;
using Domain.Interfaces;
using Domain.Model;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

internal class HomeRepository : IHomeRepository
{
    private readonly AppDbContext _context;

    public HomeRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<ICollection<JogoHomeModel>> JogosDeHojeAsync()
    {
        var data = DateTime.Now;

        return await _context
            .Jogos
            .AsNoTracking()
            .Where(x => x.Data!.Value.Date == data.Date)
            .Select(x => new JogoHomeModel()
            {
                Data = x.Data,
                GolsVisitantes = x.GolsVisitantes,
                Id = x.Id,
                FotoMandante = x.Mandante.UrlEscudo,
                Mandante = x.Mandante.Nome,
                FotoVisitante = x.Visitante.UrlEscudo,
                Visitante = x.Visitante.Nome,
                GolsMandantes = x.GolsMandantes,
                Local = x.Local,
                Rodada = x.Rodada,
                Campeonato = x.Temporada.Campeonato.Descricao
            }).ToListAsync();
    }

    public async Task<ICollection<CampeonatoModel>> CampeonatosAsync()
    {
        return await _context
            .Campeonatos
            .AsNoTracking()
            .Where(x => x.Ativo)
            .Select(x => new CampeonatoModel()
            {
                Descricao = x.Descricao,
                UrlFoto = x.UrlFoto,
                Id = x.Id
            }).ToListAsync();
    }
}