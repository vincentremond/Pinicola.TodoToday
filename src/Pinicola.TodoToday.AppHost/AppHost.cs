using System.Diagnostics;
using Microsoft.Extensions.Hosting;

Console.Title = "TodoToday";

var builder = DistributedApplication.CreateBuilder(args);

var api = builder.AddProject<Projects.Pinicola_TodoToday_Api>("api");

var web = builder.AddNpmApp("web", "../Pinicola.TodoToday.Web", "start")
    .WithReference(api)
    .WithHttpEndpoint(port: 4300, env: "PORT", name: "http")
    .WithExternalHttpEndpoints()
    .PublishAsDockerFile();

api.WithEnvironment("AllowedCorsOrigins", web.GetEndpoint("http"));

var app = builder.Build();

await app.StartAsync();

// Automatically open the web app in the default browser when double-clicked
try
{
    Process.Start(new ProcessStartInfo("http://localhost:4300") { UseShellExecute = true });
}
catch { }

await app.WaitForShutdownAsync();
