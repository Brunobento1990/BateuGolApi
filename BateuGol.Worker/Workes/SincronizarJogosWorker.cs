using System.Globalization;
using BateuGol.Worker.Application.HttpClient.Interfaces;
using BateuGol.Worker.Application.Repositories;
using Domain.Entities;
using Domain.Extensions;

namespace BateuGol.Worker.Workes;

public class SincronizarJogosWorker : BackgroundService
{
    private readonly IServiceProvider _serviceProvider;
    private readonly bool _inativo;
    private readonly int _horaExecucao;

    public SincronizarJogosWorker(IConfiguration configuration, IServiceProvider serviceProvider)
    {
        _serviceProvider = serviceProvider;
        _inativo = configuration["Workers:SincronizarJogos:Inativo"]?.ToLower() == "true";
        _horaExecucao = int.TryParse(configuration["Workers:SincronizarJogos:Tempo"], out var horaExecucao)
            ? horaExecucao
            : 12;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        try
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                if (_inativo)
                {
                    await Delay(stoppingToken);
                    continue;
                }
                
                //Para garantis que os times já foram sincronizados
                await Task.Delay(20000, stoppingToken);

                await using var scope = _serviceProvider.CreateAsyncScope();

                var httpClient = scope.ServiceProvider.GetRequiredService<IHttpClientFutebol>();


                var repositoryCampeonato = scope.ServiceProvider.GetRequiredService<ICampeonatoRepository>();
                var repositoryTime = scope.ServiceProvider.GetRequiredService<ITimeRepository>();
                var repository = scope.ServiceProvider.GetRequiredService<IJogoRepository>();

                var times = new Dictionary<string, Time>();
                var campeonatos = await repositoryCampeonato.ObterTodosAsNoTrackingAsync();


                foreach (var campeonato in campeonatos)
                {
                    if (string.IsNullOrWhiteSpace(campeonato.IdExterno))
                    {
                        continue;
                    }

                    var temporada = await repositoryCampeonato.ObterTemporadaAtualAsync(campeonato.Id);

                    if (temporada == null)
                    {
                        continue;
                    }

                    var jogos = await httpClient.ObterJogosAsync(campeonato.IdExterno);

                    if (jogos == null || jogos.Count == 0)
                    {
                        continue;
                    }

                    var jogosExistentes = await repository
                        .ObterPorIdsExternosAsync(jogos.Select(x => x.Id_jogo));

                    var listaEditar = new List<Jogo>();
                    var listaAdicionar = new Dictionary<string, Jogo>();

                    foreach (var jogo in jogos)
                    {
                        if (jogo.Mandante == null || jogo.Visitante == null)
                        {
                            continue;
                        }

                        DateTime? data = DateTime.TryParseExact(
                            $"{jogo.Data?.Trim()} {jogo.Hora?.Trim()}",
                            ["dd/MM/yyyy HH:mm", "d/MM/yyyy HH:mm"],
                            CultureInfo.GetCultureInfo("pt-BR"),
                            DateTimeStyles.None,
                            out var dataParse)
                            ? dataParse
                            : null;

                        if (jogosExistentes.TryGetValue(jogo.Id_jogo, out var existente))
                        {
                            existente.Editar(
                                rodada: jogo.Rodada,
                                numero: jogo.Num_jogo,
                                local: jogo.Local,
                                golsMandantes: jogo.Mandante?.Gols.TentarParseInt(),
                                golsVisitantes: jogo.Visitante?.Gols.TentarParseInt(),
                                data: data);

                            listaEditar.Add(existente);
                            continue;
                        }

                        if (listaAdicionar.TryGetValue(jogo.Id_jogo, out var adicionar))
                        {
                            continue;
                        }

                        Guid? mandanteId = null;
                        Guid? visitanteId = null;

                        if (times.TryGetValue(jogo.Mandante.Id, out var mandante))
                        {
                            mandanteId = mandante.Id;
                        }
                        else
                        {
                            mandante = await repositoryTime.ObterPorIdExternoAsync(jogo.Mandante.Id);
                            if (mandante == null)
                            {
                                continue;
                            }

                            times.Add(jogo.Mandante.Id, mandante);
                            mandanteId = mandante.Id;
                        }

                        if (times.TryGetValue(jogo.Visitante.Id, out var visitante))
                        {
                            visitanteId = visitante.Id;
                        }
                        else
                        {
                            visitante = await repositoryTime.ObterPorIdExternoAsync(jogo.Visitante.Id);
                            if (visitante == null)
                            {
                                continue;
                            }

                            times.Add(jogo.Visitante.Id, visitante);
                            visitanteId = visitante.Id;
                        }

                        adicionar = Jogo.Novo(
                            idExterno: jogo.Id_jogo,
                            rodada: jogo.Rodada,
                            numero: jogo.Num_jogo,
                            local: jogo.Local,
                            golsMandantes: jogo.Mandante.Gols.TentarParseInt(),
                            golsVisitantes: jogo.Visitante.Gols.TentarParseInt(),
                            data: data,
                            mandanteId: mandanteId.Value,
                            visitanteId: visitanteId.Value,
                            temporadaId: temporada.Id);

                        listaAdicionar.Add(jogo.Id_jogo, adicionar);
                    }

                    await repository.AddRangeAsync(listaAdicionar.Values);
                    repository.UpdateRange(listaEditar);

                    await repository.SaveChangesAsync();
                }

                await Delay(stoppingToken);
            }
        }
        catch (Exception e)
        {
            Console.WriteLine(e.InnerException?.Message ?? e.Message);
        }
    }

    private async Task Delay(CancellationToken stoppingToken)
    {
        var agora = DateTime.Now;
        var proximaExecucao = agora.Date.AddDays(agora.Hour >= _horaExecucao ? 1 : 0)
            .AddHours(_horaExecucao);

        var delay = proximaExecucao - agora;

        await Task.Delay(delay, stoppingToken);
    }
}