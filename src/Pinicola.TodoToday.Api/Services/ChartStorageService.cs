using System.Collections.Immutable;
using System.Text.Json;
using System.Text.Json.Serialization;
using Pinicola.TodoToday.Api.Models;

namespace Pinicola.TodoToday.Api.Services;

public interface IChartStorageService
{
    Task<ImmutableList<ChartSummary>> ListChartsAsync(CancellationToken ct);
    Task<Chart?> GetChartAsync(Guid id, CancellationToken ct);
    Task<Chart> SaveChartAsync(Chart chart, CancellationToken ct);
    Task<bool> DeleteChartAsync(Guid id, CancellationToken ct);
}

public class SingleLineTodoItemConverter : JsonConverter<TodoItem>
{
    private static readonly JsonSerializerOptions _compactOptions = new()
    {
        WriteIndented = false,
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        PropertyNameCaseInsensitive = true,
    };

    public override TodoItem? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        return JsonSerializer.Deserialize<TodoItem>(ref reader, _compactOptions);
    }

    public override void Write(Utf8JsonWriter writer, TodoItem value, JsonSerializerOptions options)
    {
        var json = JsonSerializer.Serialize(value, _compactOptions);
        if (options.WriteIndented)
        {
            var indent = new string(' ', writer.CurrentDepth * 2);
            writer.WriteRawValue($"\n{indent}{json}", skipInputValidation: true);
        }
        else
        {
            writer.WriteRawValue(json, skipInputValidation: true);
        }
    }
}

public class ChartStorageService : IChartStorageService
{
    private readonly string _storagePath;
    private readonly SemaphoreSlim _lock = new(1, 1);

    private static readonly JsonSerializerOptions _jsonOptions = new()
    {
        WriteIndented = true,
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        PropertyNameCaseInsensitive = true,
        Converters = { new SingleLineTodoItemConverter() },
    };

    public ChartStorageService(IConfiguration configuration)
    {
        _storagePath = configuration.GetValue<string>("Storage:Path")
            ?? throw new InvalidOperationException("Storage:Path not configured");

        if (!Directory.Exists(_storagePath))
        {
            Directory.CreateDirectory(_storagePath);
        }
    }

    // Constructor for testing — allows injecting a custom path
    public ChartStorageService(string storagePath)
    {
        _storagePath = storagePath;

        if (!Directory.Exists(_storagePath))
        {
            Directory.CreateDirectory(_storagePath);
        }
    }

    public async Task<ImmutableList<ChartSummary>> ListChartsAsync(CancellationToken ct)
    {
        await _lock.WaitAsync(ct);
        try
        {
            var summaries = new List<ChartSummary>();
            var files = Directory.GetFiles(_storagePath, "*.json");

            foreach (var file in files)
            {
                try
                {
                    var json = await File.ReadAllTextAsync(file, ct);
                    var chart = JsonSerializer.Deserialize<Chart>(json, _jsonOptions);
                    if (chart is not null)
                    {
                        var q = chart.Quadrants;
                        var itemCount = (q?.UrgentImportant?.Count ?? 0)
                                      + (q?.ImportantNotUrgent?.Count ?? 0)
                                      + (q?.UrgentNotImportant?.Count ?? 0)
                                      + (q?.NotUrgentNotImportant?.Count ?? 0);

                        summaries.Add(new ChartSummary
                        {
                            Id = chart.Id,
                            Name = chart.Name,
                            CreatedAt = chart.CreatedAt,
                            UpdatedAt = chart.UpdatedAt,
                            ItemCount = itemCount,
                        });
                    }
                }
                catch (Exception)
                {
                    try
                    {
                        var corruptedDir = Path.Combine(_storagePath, "_corrupted");
                        if (!Directory.Exists(corruptedDir))
                        {
                            Directory.CreateDirectory(corruptedDir);
                        }
                        var filename = Path.GetFileName(file);
                        File.Move(file, Path.Combine(corruptedDir, filename), overwrite: true);
                    }
                    catch
                    {
                        // Ignore move errors if file is locked
                    }
                }
            }

            return summaries.OrderByDescending(c => c.CreatedAt).ToImmutableList();
        }
        finally
        {
            _lock.Release();
        }
    }

    public async Task<Chart?> GetChartAsync(Guid id, CancellationToken ct)
    {
        await _lock.WaitAsync(ct);
        try
        {
            var filePath = GetFilePath(id);
            if (!File.Exists(filePath))
            {
                return null;
            }

            var json = await File.ReadAllTextAsync(filePath, ct);
            return JsonSerializer.Deserialize<Chart>(json, _jsonOptions);
        }
        finally
        {
            _lock.Release();
        }
    }

    public async Task<Chart> SaveChartAsync(Chart chart, CancellationToken ct)
    {
        await _lock.WaitAsync(ct);
        try
        {
            var filePath = GetFilePath(chart.Id);
            var json = JsonSerializer.Serialize(chart, _jsonOptions);
            await File.WriteAllTextAsync(filePath, json, ct);
            return chart;
        }
        finally
        {
            _lock.Release();
        }
    }

    public async Task<bool> DeleteChartAsync(Guid id, CancellationToken ct)
    {
        await _lock.WaitAsync(ct);
        try
        {
            var filePath = GetFilePath(id);
            if (!File.Exists(filePath))
            {
                return false;
            }

            var trashDir = Path.Combine(_storagePath, "_trash");
            if (!Directory.Exists(trashDir))
            {
                Directory.CreateDirectory(trashDir);
            }

            var targetPath = Path.Combine(trashDir, $"{id}.json");
            File.Move(filePath, targetPath, overwrite: true);
            return true;
        }
        finally
        {
            _lock.Release();
        }
    }

    private string GetFilePath(Guid id) => Path.Combine(_storagePath, $"{id}.json");
}
