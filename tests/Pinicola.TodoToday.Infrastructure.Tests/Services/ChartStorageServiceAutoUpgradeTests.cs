using System.Collections.Immutable;
using System.Text.Json;
using Pinicola.TodoToday.Domain.Models;
using Pinicola.TodoToday.Domain.Models.Monads;
using Pinicola.TodoToday.Infrastructure.Services;
using Pinicola.TodoToday.Infrastructure.Upgraders;

namespace Pinicola.TodoToday.Infrastructure.Tests.Services;

[TestFixture]
public class ChartStorageServiceAutoUpgradeTests
{
    private string _testDir = null!;
    private ChartStorageService _service = null!;
    private static readonly CancellationToken _ct = CancellationToken.None;

    [SetUp]
    public void SetUp()
    {
        _testDir = Path.Combine(Path.GetTempPath(), "TodoTodayUpgradeTests_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(_testDir);
        _service = new ChartStorageService(
            _testDir,
            new ChartDocumentMigrationPipeline(
                new V1ToV2ChartDocumentUpgrader(),
                new V2ToV3ChartDocumentUpgrader(),
                new V3ToV4ChartDocumentUpgrader(),
                new V4ToV5ChartDocumentUpgrader()));
    }

    [TearDown]
    public void TearDown()
    {
        if (Directory.Exists(_testDir))
        {
            Directory.Delete(_testDir, recursive: true);
        }
    }

    [Test]
    public async Task GetChartAsync_OutdatedUnversionedDocumentOnDisk_ReturnsUpgradedChartAndRewritesFileWithSchemaVersion5()
    {
        // Arrange - Write an unversioned legacy JSON directly to disk
        var chartId = Guid.NewGuid();
        var itemId = Guid.NewGuid();
        var legacyJson = $$"""
        {
          "id": "{{chartId}}",
          "name": "Old Eisenhower Matrix",
          "createdAt": "2026-01-01T00:00:00Z",
          "updatedAt": "2026-01-01T00:00:00Z",
          "isReadOnly": false,
          "quadrants": {
            "urgentImportant": [
              {
                "id": "{{itemId}}",
                "createdAt": "2026-01-01T00:00:00Z",
                "updatedAt": null,
                "sortOrder": 0,
                "title": "Legacy Item",
                "status": "active",
                "isStarted": true
              }
            ],
            "importantNotUrgent": [],
            "urgentNotImportant": [],
            "notUrgentNotImportant": []
          }
        }
        """;

        var filePath = Path.Combine(_testDir, $"{chartId}.json");
        await File.WriteAllTextAsync(filePath, legacyJson, _ct);

        // Act
        var loaded = await _service.GetChartAsync(chartId, _ct);

        // Assert - Loaded domain entity is intact
        loaded.Should().NotBeNull();
        loaded!.Id.Should().Be(chartId);
        loaded.Name.Should().Be("Old Eisenhower Matrix");
        loaded.Quadrants.UrgentImportant.Should().ContainSingle();
        var loadedItem = loaded.Quadrants.UrgentImportant[0];
        loadedItem.Id.Should().Be(itemId);
        loadedItem.Title.Should().Be("Legacy Item");
        loadedItem.Description.Should().BeEmpty();
        (loadedItem.DueDate is None).Should().BeTrue();
        loadedItem.Status.Should().Be(TodoItemStatus.Active);
        loadedItem.IsStarted.Should().BeTrue();
        loaded.Quadrants.Inbox.Should().BeEmpty();

        // Assert - The file on disk was automatically upgraded to schemaVersion: 5
        var upgradedDiskContent = await File.ReadAllTextAsync(filePath, _ct);
        using var jsonDoc = JsonDocument.Parse(upgradedDiskContent);
        var root = jsonDoc.RootElement;

        root.TryGetProperty("schemaVersion", out var schemaVersionProp).Should().BeTrue();
        schemaVersionProp.GetInt32().Should().Be(5);

        // Subsequent call should read the upgraded file smoothly
        var secondLoad = await _service.GetChartAsync(chartId, _ct);
        secondLoad.Should().NotBeNull();
        secondLoad!.Id.Should().Be(chartId);
    }

    [Test]
    public async Task ListChartsAsync_MultipleOutdatedDocumentsOnDisk_UpgradesAllFilesOnDiskToSchemaVersion5()
    {
        // Arrange - Write 2 unversioned legacy charts directly to disk
        var id1 = Guid.NewGuid();
        var id2 = Guid.NewGuid();

        var legacyJson1 = $$"""
        {
          "Id": "{{id1}}",
          "Name": "Legacy Chart 1",
          "CreatedAt": "2026-01-01T00:00:00Z",
          "UpdatedAt": null,
          "IsReadOnly": false,
          "Quadrants": {
            "UrgentImportant": [],
            "ImportantNotUrgent": [],
            "UrgentNotImportant": [],
            "NotUrgentNotImportant": []
          }
        }
        """;

        var legacyJson2 = $$"""
        {
          "Id": "{{id2}}",
          "Name": "Legacy Chart 2",
          "CreatedAt": "2026-01-02T00:00:00Z",
          "UpdatedAt": null,
          "IsReadOnly": false,
          "Quadrants": {
            "UrgentImportant": [],
            "ImportantNotUrgent": [],
            "UrgentNotImportant": [],
            "NotUrgentNotImportant": []
          }
        }
        """;

        var file1 = Path.Combine(_testDir, $"{id1}.json");
        var file2 = Path.Combine(_testDir, $"{id2}.json");
        await File.WriteAllTextAsync(file1, legacyJson1, _ct);
        await File.WriteAllTextAsync(file2, legacyJson2, _ct);

        // Act
        var charts = await _service.ListChartsAsync(_ct);

        // Assert - All charts returned
        charts.Should().HaveCount(2);

        // Assert - Both files on disk have been upgraded to schemaVersion 5
        var content1 = await File.ReadAllTextAsync(file1, _ct);
        var content2 = await File.ReadAllTextAsync(file2, _ct);

        using (var doc1 = JsonDocument.Parse(content1))
        {
            doc1.RootElement.GetProperty("schemaVersion").GetInt32().Should().Be(5);
        }

        using (var doc2 = JsonDocument.Parse(content2))
        {
            doc2.RootElement.GetProperty("schemaVersion").GetInt32().Should().Be(5);
        }
    }

    [Test]
    public async Task SaveChartAsync_AlwaysWritesDocumentWithSchemaVersion5()
    {
        // Arrange
        var now = DateTimeOffset.UtcNow;
        var chart = new Chart
        {
            Id = Guid.NewGuid(),
            Name = "Brand New Chart",
            CreatedAt = now,
            UpdatedAt = now,
            IsReadOnly = false,
            Quadrants = new Quadrants
            {
                UrgentImportant = ImmutableList<TodoItem>.Empty,
                ImportantNotUrgent = ImmutableList<TodoItem>.Empty,
                UrgentNotImportant = ImmutableList<TodoItem>.Empty,
                NotUrgentNotImportant = ImmutableList<TodoItem>.Empty,
                Inbox = ImmutableList<TodoItem>.Empty,
            },
        };

        // Act
        await _service.SaveChartAsync(chart, _ct);

        // Assert
        var filePath = Path.Combine(_testDir, $"{chart.Id}.json");
        File.Exists(filePath).Should().BeTrue();

        var diskContent = await File.ReadAllTextAsync(filePath, _ct);
        using var jsonDoc = JsonDocument.Parse(diskContent);
        jsonDoc.RootElement.GetProperty("schemaVersion").GetInt32().Should().Be(5);
    }
}
