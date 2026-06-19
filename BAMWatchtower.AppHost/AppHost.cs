var builder = DistributedApplication.CreateBuilder(args);

var postgres = builder.AddPostgres("postgres")
    .WithPgAdmin()
    .WithDataVolume("bamwatchtower-postgres-data")  // persists DB across Aspire restarts
    .AddDatabase("bamwatchtower-db");

// Migrator runs once, applies all EF Core migrations, then exits.
// The API waits for it to complete successfully before starting.
var migrator = builder.AddProject<Projects.BAMWatchtower_Migrator>("bamwatchtower-migrator")
    .WithReference(postgres)
    .WaitFor(postgres);

var api = builder.AddProject<Projects.BAMWatchtower_Host>("bamwatchtower-api")
    .WithReference(postgres)
    .WaitFor(postgres)
    .WaitForCompletion(migrator);

builder.AddNpmApp("frontend", "../frontend")
    .WithReference(api)
    .WithHttpEndpoint(targetPort: 5173, env: "PORT")
    .WithExternalHttpEndpoints();

builder.Build().Run();


