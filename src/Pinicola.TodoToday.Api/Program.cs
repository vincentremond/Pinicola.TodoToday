using Serilog;
using System.Text.Json;
using System.Text.Json.Serialization;
using Pinicola.TodoToday.Api.Endpoints;
using Pinicola.TodoToday.Api.Services;
using Pinicola.TodoToday.Api.UseCases;

Log.Logger = new LoggerConfiguration()
    .WriteTo.Console()
    .CreateLogger();

var builder = WebApplication.CreateBuilder(args);

builder.Host.UseSerilog();

// Configure JSON serialization
builder.Services.ConfigureHttpJsonOptions(options =>
{
    options.SerializerOptions.PropertyNamingPolicy = JsonNamingPolicy.CamelCase;
    options.SerializerOptions.Converters.Add(new JsonStringEnumConverter());
});

// Register services & use cases
builder.Services.AddSingleton<IChartStorageService, ChartStorageService>();
builder.Services.AddUseCases();

// Swagger / OpenAPI
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// CORS — allow Angular dev server
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
    {
        policy.WithOrigins("http://localhost:4200")
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

var app = builder.Build();

app.UseSerilogRequestLogging();

app.UseCors();

// Enable Swagger UI
app.UseSwagger();
app.UseSwaggerUI();

// Map API endpoints
app.MapChartEndpoints();
app.MapTodoEndpoints();

app.Run();

// Make Program accessible for integration tests
public partial class Program;
