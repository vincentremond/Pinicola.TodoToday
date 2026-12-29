using System.Text.Json;
using System.Text.Json.Serialization;
using Pinicola.TodoToday.Api.Endpoints;
using Pinicola.TodoToday.Api.Extensions;
using Pinicola.TodoToday.Api.Mappers;
using Pinicola.TodoToday.Domain.UseCases;
using Pinicola.TodoToday.Infrastructure;
using Serilog;
using Serilog.Formatting.Compact;

var filteredArgs = args.Where(a => a != "--generate-openapi").ToArray();
var builder = WebApplication.CreateBuilder(filteredArgs);
builder.AddServiceDefaults();

var logPath = builder.Configuration["Serilog:FilePath"]
    ?? Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
        "Pinicola.TodoToday",
        "logs",
        "api-.jsonl");

Log.Logger = new LoggerConfiguration()
    .ReadFrom.Configuration(builder.Configuration)
    .Enrich.FromLogContext()
    .WriteTo.Console()
    .WriteTo.File(
        formatter: new CompactJsonFormatter(),
        path: logPath,
        rollingInterval: RollingInterval.Day,
        retainedFileCountLimit: 7,
        shared: true)
    .CreateLogger();

builder.Host.UseSerilog();

// Configure JSON serialization
builder.Services.ConfigureHttpJsonOptions(options =>
{
    options.SerializerOptions.PropertyNamingPolicy = JsonNamingPolicy.CamelCase;
    options.SerializerOptions.Converters.Add(new JsonStringEnumConverter(JsonNamingPolicy.CamelCase));
});

// Register services, mappers & use cases
builder.Services.AddInfrastructure();
builder.Services.AddUseCases();
builder.Services.AddApiMappers();

// Swagger / OpenAPI
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var allowedCorsOrigins = builder.Configuration["AllowedCorsOrigins"]?.Split(',', StringSplitOptions.RemoveEmptyEntries) ?? Array.Empty<string>();

// CORS — allow frontend
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
    {
        if (allowedCorsOrigins.Length > 0)
        {
            policy.WithOrigins(allowedCorsOrigins)
                  .AllowAnyHeader()
                  .AllowAnyMethod();
        }
        else
        {
            policy.WithOrigins("http://localhost:4200") // Fallback
                  .AllowAnyHeader()
                  .AllowAnyMethod();
        }
    });
});

var app = builder.Build();
app.MapDefaultEndpoints();

app.UseSerilogRequestLogging();

app.UseCors();

// Enable Swagger UI
app.UseSwagger();
app.UseSwaggerUI();

// Redirect root to Swagger UI
app.MapGet("/", () => Results.Redirect("/swagger"));

// Map API endpoints
app.MapChartEndpoints();
app.MapTodoEndpoints();

try
{
    if (args.Contains("--generate-openapi"))
    {
        await app.StartAsync();
        var swaggerProvider = app.Services.GetRequiredService<Swashbuckle.AspNetCore.Swagger.ISwaggerProvider>();
        var swaggerDoc = swaggerProvider.GetSwagger("v1", null, null);
        using var writer = new StringWriter();
        var jsonWriter = new Microsoft.OpenApi.OpenApiJsonWriter(writer);
        swaggerDoc.SerializeAsV3(jsonWriter);
        var json = writer.ToString();
        var outputPath = Path.GetFullPath(Path.Combine(builder.Environment.ContentRootPath, "..", "openapi.json"));
        File.WriteAllText(outputPath, json);
        Console.WriteLine($"[OpenAPI] Published openapi definition to {outputPath}");
        await app.StopAsync();
        return;
    }

    app.Run();
}
finally
{
    Log.CloseAndFlush();
}

// Make Program accessible for integration tests
namespace Pinicola.TodoToday.Api
{
    public partial class Program;
}
