using BateuGol.Worker.Infrastructure;
using BateuGol.Worker.Workes;
using Data;

var builder = Host.CreateApplicationBuilder(args);

builder.Services.AddInjecaoDbContext(builder.Configuration).AddWorkerInfrastructure(builder.Configuration);

builder.Services.AddHostedService<SincronizarTimeWorker>();
builder.Services.AddHostedService<SincronizarJogosWorker>();

var host = builder.Build();

host.Run();