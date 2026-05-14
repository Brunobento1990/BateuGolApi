namespace Api.Configurations;

public static class ConfigureCors
{
    public static IServiceCollection InjectCors(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddCors(options =>
        {
            options.AddPolicy(name: "base",
                policy =>
                {
                    policy.WithOrigins(configuration["Origins"]?.Split("|") ?? [])
                        .AllowAnyMethod()
                        .WithExposedHeaders("Content-Disposition", "Novotoken")
                        .AllowAnyHeader();
                });
        });

        return services;
    }
}