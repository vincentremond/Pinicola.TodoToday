var builder = DistributedApplication.CreateBuilder(args);

var api = builder.AddProject<Projects.Pinicola_TodoToday_Api>("api");

var web = builder.AddNpmApp("web", "../Pinicola.TodoToday.Web", "start")
    .WithReference(api)
    .WithHttpEndpoint(env: "PORT")
    .WithExternalHttpEndpoints()
    .PublishAsDockerFile();

api.WithEnvironment("AllowedCorsOrigins", web.GetEndpoint("http"));

builder.Build().Run();
