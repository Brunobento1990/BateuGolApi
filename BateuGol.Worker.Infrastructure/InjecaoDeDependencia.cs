using BateuGol.Worker.Application.HttpClient.Interfaces;
using BateuGol.Worker.Application.Repositories;
using BateuGol.Worker.Infrastructure.HttpClient.Implementacoes;
using BateuGol.Worker.Infrastructure.Repositories;
using Domain.Enuns;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace BateuGol.Worker.Infrastructure;

public static class InjecaoDeDependencia
{
    public static IServiceCollection AddWorkerInfrastructure(this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));
        services.AddScoped<ITimeRepository, TimeRepository>();
        services.AddScoped<ICampeonatoRepository, CampeonatoRepository>();
        services.AddScoped<IJogoRepository, JogoRepository>();

        services.AddScoped<IHttpClientFutebol, HttpClientFutebol>();

        services.AddHttpClientFutebol(configuration);

        return services;
    }

    private static void AddHttpClientFutebol(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddHttpClient(nameof(TipoHttpClientEnum.ApiFutebol),
            client => { client.BaseAddress = new Uri(configuration["ApiFutebol:BaseUrl"]!); });
    }
}