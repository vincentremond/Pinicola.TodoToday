using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Pinicola.TodoToday.AppHost;
using Serilog;

SystemTrayService.InitializeConsole();

var builder = DistributedApplication.CreateBuilder(args);

var logPath = builder.Configuration["Serilog:FilePath"]
              ?? Path.Combine(builder.Environment.ContentRootPath, "logs", "apphost-.log");

Log.Logger = new LoggerConfiguration()
    .ReadFrom.Configuration(builder.Configuration)
    .Enrich.FromLogContext()
    .WriteTo.Sink(BufferedConsoleSink.Instance)
    .WriteTo.File(
        path: logPath,
        rollingInterval: RollingInterval.Day,
        retainedFileCountLimit: 7,
        shared: true
    )
    .CreateLogger();

builder.Services.AddSerilog(Log.Logger, dispose: true);
builder.Services.AddHostedService<SystemTrayService>();

var api = builder.AddDotnetProject("api", "../Pinicola.TodoToday.Api/Pinicola.TodoToday.Api.csproj")
    .WithHttpHealthCheck("/health");

var web = builder.AddJavaScriptApp("web", "../Pinicola.TodoToday.Web", "start")
    .WithReference(api)
    .WaitFor(api)
    .WithHttpEndpoint(port: 4300, env: "PORT", name: "http")
    .WithExternalHttpEndpoints()
    .WithHttpHealthCheck("/health")
    .PublishAsDockerFile();

api.WithEnvironment("AllowedCorsOrigins", web.GetEndpoint("http"));

var app = builder.Build();

try
{
    await app.StartAsync();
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
