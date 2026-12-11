using Aspire.Hosting;

var builder = DistributedApplication.CreateBuilder(args);

// БД и Redis живут в docker-compose (deploy/), Aspire только подключается.
var db = builder.AddConnectionString("grandseller");
var cache = builder.AddConnectionString("cache");

builder.AddDotnetProject("api", "../../services/api/GrandSeller.Api.csproj")
    .WithReference(db)
    .WithReference(cache)
    .WithHttpEndpoint(port: 5080, name: "http")
    .WithExternalHttpEndpoints();

builder.AddDotnetProject("worker", "../../services/worker/GrandSeller.Worker.csproj")
    .WithReference(db)
    .WithReference(cache);

builder.Build().Run();