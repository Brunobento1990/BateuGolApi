using Application.Interface;
using Application.Service;
using Microsoft.Extensions.DependencyInjection;

namespace Application;

public static class InjecaoDeDependecia
{
    public static IServiceCollection AddServices(this IServiceCollection services)
    {
        services.AddScoped<IHomeService, HomeService>();

        return services;
    }
}