using System.Collections.Immutable;
using System.Text.Json;
using Microsoft.Extensions.Configuration;
using Pinicola.TodoToday.Domain.Models;
using Pinicola.TodoToday.Domain.Services;
using Pinicola.TodoToday.Infrastructure.Converters;
using Pinicola.TodoToday.Infrastructure.Mappers;
using Pinicola.TodoToday.Infrastructure.Upgraders;

namespace Pinicola.TodoToday.Infrastructure.Services;

public class ChartStorageService : IChartStorageService
{
    private readonly string _storagePath;
    private readonly IChartDocumentMigrationPipeline _migrationPipeline;
    private readonly SemaphoreSlim _lock = new(1, 1);

    private static readonly JsonSerializerOptions _jsonOptions = new()
    {
        WriteIndented = true,
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        PropertyNameCaseInsensitive = true,
        Converters = { new SingleLineTodoItemConverter() },
    };

    public ChartStorageService(
        IConfiguration configuration,
        IChartDocumentMigrationPipeline migrationPipeline)
    {
        ArgumentNullException.ThrowIfNull(configuration);
        ArgumentNullException.ThrowIfNull(migrationPipeline);
        _storagePath = configuration["Storage:Path"]
                       ?? throw new InvalidOperationException("Storage:Path not configured");
        _migrationPipeline = migrationPipeline;

        if (!Directory.Exists(_storagePath))
        {
            Directory.CreateDirectory(_storagePath);
        }
    }

    // Constructor for testing — allows injecting a custom path and migration pipeline
    public ChartStorageService(
        string storagePath,
        IChartDocumentMigrationPipeline migrationPipeline)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(storagePath);
        ArgumentNullException.ThrowIfNull(migrationPipeline);
        _storagePath = storagePath;
        _migrationPipeline = migrationPipeline;

        if (!Directory.Exists(_storagePath))
        {
            Directory.CreateDirectory(_storagePath);
        }
    }

    public async Task<ImmutableList<Chart>> ListChartsAsync(CancellationToken ct)
    {
        await _lock.WaitAsync(ct);
        try
        {
            var charts = new List<Chart>();
            var files = Directory.GetFiles(_storagePath, "*.json");

            foreach (var file in files)
            {
                var json = await File.ReadAllTextAsync(file, ct);
                var (document, wasUpgraded) = _migrationPipeline.DeserializeAndUpgrade(json);

                if (wasUpgraded)
                {
                    var upgradedJson = JsonSerializer.Serialize(document, _jsonOptions);
                    await File.WriteAllTextAsync(file, upgradedJson, ct);
                }

                charts.Add(document.ToDomain());
            }

            return charts.OrderByDescending(c => c.CreatedAt).ToImmutableList();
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
            var (document, wasUpgraded) = _migrationPipeline.DeserializeAndUpgrade(json);

            if (wasUpgraded)
            {
                var upgradedJson = JsonSerializer.Serialize(document, _jsonOptions);
                await File.WriteAllTextAsync(filePath, upgradedJson, ct);
            }

            return document.ToDomain();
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
            var document = chart.ToDocument();
            var json = JsonSerializer.Serialize(document, _jsonOptions);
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
