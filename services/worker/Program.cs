using GrandSeller.Infrastructure;
using GrandSeller.Worker;

var builder = Host.CreateApplicationBuilder(args);

builder.AddServiceDefaults();
builder.Services.AddHostedService<Worker>();
builder.Services.AddCatalogModule(builder.Configuration);

var host = builder.Build();
host.Run();
