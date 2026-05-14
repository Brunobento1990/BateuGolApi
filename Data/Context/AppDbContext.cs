using Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Data.Context;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<Campeonato> Campeonatos { get; set; }
    public DbSet<Jogo> Jogos { get; set; }
    public DbSet<Time> Times { get; set; }
    public DbSet<Temporada> Temporadas { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);

        var brasileirao = new Campeonato(id: Guid.Parse("dad52469-fc52-45de-8184-0b0a92895572"),
            dataDeCadastro: DateTime.MinValue, dataDeAtualizacao: null, descricao: "Campeonato brasileiro",
            idExterno: "1260611", urlFoto: null, ativo: true);

        var copaDoBrasil = new Campeonato(id: Guid.Parse("f9cc9e4e-a118-4606-a23e-a84347e85b92"),
            dataDeCadastro: DateTime.MinValue, dataDeAtualizacao: null, descricao: "Copa do brasil",
            idExterno: "1260615", urlFoto: null, ativo: true);

        var temporadaBrasileirao = new Temporada(id: Guid.Parse("727a97b0-2aa4-4a51-b24c-b03f646213f8"),
            dataDeCadastro: DateTime.MinValue, dataDeAtualizacao: null, descricao: "2026",
            campeonatoId: brasileirao.Id, atual: true, anoInicio: 2026, anoFim: null);

        var temporadaCopaDoBrasil = new Temporada(id: Guid.Parse("2de55a83-eec9-446e-a551-9d9b6987b2d6"),
            dataDeCadastro: DateTime.MinValue, dataDeAtualizacao: null, descricao: "2026",
            campeonatoId: copaDoBrasil.Id, atual: true, anoInicio: 2026, anoFim: null);

        modelBuilder.Entity<Campeonato>()
            .HasData(new List<Campeonato>()
            {
                brasileirao,
                copaDoBrasil
            });

        modelBuilder.Entity<Temporada>()
            .HasData(new List<Temporada>()
            {
                temporadaBrasileirao,
                temporadaCopaDoBrasil
            });

        base.OnModelCreating(modelBuilder);
    }
}