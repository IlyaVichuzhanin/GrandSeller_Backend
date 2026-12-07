using Aspire.Hosting;
using Aspire.Hosting.ApplicationModel;

var builder = DistributedApplication.CreateBuilder(args);

var pgPassword = builder.AddParameter("pg-password", secret: true);

var postgres = builder.AddPostgres("postgres", password: pgPassword)
    .WithDataVolume()
    .WithLifetime(ContainerLifetime.Persistent)
    .WithPgAdmin();

var db = postgres.AddDatabase("grandseller");

var redis = builder.AddRedis("cache")
    .WithDataVolume()
    .WithLifetime(ContainerLifetime.Persistent);

builder.AddProject("api", "../../services/api/GrandSeller.Api.csproj")
    .WithReference(db).WaitFor(db)
    .WithReference(redis)
    .WithExternalHttpEndpoints();

builder.AddProject("worker", "../../services/worker/GrandSeller.Worker.csproj")
    .WithReference(db).WaitFor(db)
    .WithReference(redis);

builder.Build().Run();
