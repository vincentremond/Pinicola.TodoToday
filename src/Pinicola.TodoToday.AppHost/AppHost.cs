using System.Diagnostics;
using Microsoft.Extensions.Hosting;
using Serilog;

Console.Title = "TodoToday";

var builder = DistributedApplication.CreateBuilder(args);

var logPath = builder.Configuration["Serilog:FilePath"]
              ?? Path.Combine(builder.Environment.ContentRootPath, "logs", "apphost-.log");

Log.Logger = new LoggerConfiguration()
    .ReadFrom.Configuration(builder.Configuration)
    .Enrich.FromLogContext()
    .WriteTo.Console()
    .WriteTo.File(
        path: logPath,
        rollingInterval: RollingInterval.Day,
        retainedFileCountLimit: 7,
        shared: true
    )
    .CreateLogger();

builder.Services.AddSerilog(Log.Logger, dispose: true);

var api = builder.AddProject<Projects.Pinicola_TodoToday_Api>("api");

var web = builder.AddNpmApp("web", "../Pinicola.TodoToday.Web", "start")
    .WithReference(api)
    .WithHttpEndpoint(port: 4300, env: "PORT", name: "http")
    .WithExternalHttpEndpoints()
    .PublishAsDockerFile();

api.WithEnvironment("AllowedCorsOrigins", web.GetEndpoint("http"));

var app = builder.Build();

try
{
    await app.StartAsync();

    // Automatically open the web app in the default browser when double-clicked
    try
    {
        Process.Start(new ProcessStartInfo("http://localhost:4300") { UseShellExecute = true });
    }
    catch (Exception ex)
    {
        Log.Error(ex, "An error occurred while opening the web app");
    }

    await app.WaitForShutdownAsync();
}
catch (Exception ex)
{
    Log.Error(ex, "An error occurred while starting the application");
}
finally
{
    Log.CloseAndFlush();
}
