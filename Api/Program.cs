using System.Text.Json.Serialization;
using Api.Configurations;
using Api.Controller;
using Application;
using Data;
using Data.Context;
using Infrastructure;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.ConfigureHttpJsonOptions(options =>
{
    options.SerializerOptions.DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull;
});

builder.Services
    .InjectCors(builder.Configuration)
    .AddInfrastructure(builder.Configuration).AddInjecaoDbContext(builder.Configuration).AddServices();

var app = builder.Build();

app.MaperControllerHome();

app.UseCors("base");

_ = Task.Run(async () =>
{
    try
    {
        using var scope = app.Services.CreateScope();
        var dbContext = scope.ServiceProvider.GetService<AppDbContext>();
        if (dbContext != null)
        {
            await dbContext.Database.MigrateAsync();
        }
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Falha ao executar rotinas iniciais de banco: {ex.Message}");
    }
});

app.Run();