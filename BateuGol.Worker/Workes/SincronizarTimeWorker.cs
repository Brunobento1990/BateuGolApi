using BateuGol.Worker.Application.HttpClient.Interfaces;
using BateuGol.Worker.Application.Repositories;
using Domain.Entities;

namespace BateuGol.Worker.Workes;

public class SincronizarTimeWorker : BackgroundService
{
    private readonly IServiceProvider _serviceProvider;
    private readonly bool _inativo;
    private readonly int _horaExecucao;

    public SincronizarTimeWorker(IConfiguration configuration, IServiceProvider serviceProvider)
    {
        _serviceProvider = serviceProvider;
        _inativo = configuration["Workers:SincronizarTime:Inativo"]?.ToLower() == "true";
        _horaExecucao = int.TryParse(configuration["Workers:SincronizarTime:Tempo"], out var horaExecucao)
            ? horaExecucao
            : 10;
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

                await using var scope = _serviceProvider.CreateAsyncScope();

                var httpClient = scope.ServiceProvider.GetRequiredService<IHttpClientFutebol>();


                var repositoryCampeonato = scope.ServiceProvider.GetRequiredService<ICampeonatoRepository>();
                var repository = scope.ServiceProvider.GetRequiredService<ITimeRepository>();

                var campeonatos = await repositoryCampeonato.ObterTodosAsNoTrackingAsync();


                foreach (var campeonato in campeonatos)
                {
                    if (string.IsNullOrWhiteSpace(campeonato.IdExterno))
                    {
                        continue;
                    }

                    var times = await httpClient.ObterTimesAsync(campeonato.IdExterno);

                    if (times == null || times.Count == 0)
                    {
                        continue;
                    }

                    var timesExistentes = await repository
                        .ObterPorIdsExternosAsync(times.Select(x => x.Time_id));

                    var listaEditar = new List<Time>();
                    var listaAdicionar = new Dictionary<string, Time>();

                    foreach (var time in times)
                    {
                        if (timesExistentes.TryGetValue(time.Time_id, out var existente))
                        {
                            existente.Editar(time.Nome_popular, time.Escudo);
                            listaEditar.Add(existente);
                            continue;
                        }

                        if (listaAdicionar.TryGetValue(time.Time_id, out var adicionar))
                        {
                            continue;
                        }

                        adicionar = Time.Novo(time.Nome_popular, time.Escudo, time.Time_id);
                        listaAdicionar.Add(time.Time_id, adicionar);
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