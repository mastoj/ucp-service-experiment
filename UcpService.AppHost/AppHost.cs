using Projects;

var builder = DistributedApplication.CreateBuilder(args);

var postgres = builder
    .AddPostgres("postgres")
    .WithDataVolume();


var pgAdmin = postgres
.WithPgAdmin(pg => pg.WithUrlForEndpoint("http", url =>
{
    url.DisplayText = "PGAdmin";
}).WithHostPort(55666).WithParentRelationship(postgres));

var ucpDatabase = postgres.AddDatabase("ucpdb");

builder.AddProject<UcpService_Api>("ucpservice-api")
    .WithReference(ucpDatabase);

builder.Build().Run();
