using System.Collections.Immutable;
using Pinicola.TodoToday.Api.Models;
using Pinicola.TodoToday.Api.Services;

namespace Pinicola.TodoToday.Api.Tests.Services;

[TestFixture]
public class ChartStorageServiceTests
{
    private string _testDir = null!;
    private ChartStorageService _service = null!;
    private static readonly CancellationToken _ct = CancellationToken.None;

    [SetUp]
    public void SetUp()
    {
        _testDir = Path.Combine(Path.GetTempPath(), "TodoTodayTests_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(_testDir);
        _service = new ChartStorageService(_testDir);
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
    public async Task ListCharts_EmptyDirectory_ReturnsEmptyList()
    {
        // Arrange & Act
        var result = await _service.ListChartsAsync(_ct);

        // Assert
        result.Should().BeEmpty();
    }

    [Test]
    public async Task SaveAndGetChart_RoundTrips()
    {
        // Arrange
        var chart = CreateTestChart("Test Chart");

        // Act
        await _service.SaveChartAsync(chart, _ct);
        var loaded = await _service.GetChartAsync(chart.Id, _ct);

        // Assert
        loaded.Should().NotBeNull();
        loaded!.Id.Should().Be(chart.Id);
        loaded.Name.Should().Be("Test Chart");
    }

    [Test]
    public async Task ListCharts_ReturnsAllSavedCharts()
    {
        // Arrange
        await _service.SaveChartAsync(CreateTestChart("Chart 1"), _ct);
        await _service.SaveChartAsync(CreateTestChart("Chart 2"), _ct);
        await _service.SaveChartAsync(CreateTestChart("Chart 3"), _ct);

        // Act
        var result = await _service.ListChartsAsync(_ct);

        // Assert
        result.Should().HaveCount(3);
    }

    [Test]
    public async Task ListCharts_WithPascalCaseJsonFiles_ReturnsCharts()
    {
        // Arrange - Write 2 charts with PascalCase JSON keys directly to disk
        var id1 = Guid.NewGuid();
        var id2 = Guid.NewGuid();

        var json1 = $$"""
        {
          "Id": "{{id1}}",
          "Name": "PascalCase Chart 1",
          "CreatedAt": "2026-01-01T00:00:00Z",
          "UpdatedAt": "2026-01-01T00:00:00Z",
          "IsReadOnly": false,
          "Quadrants": {
            "UrgentImportant": [],
            "ImportantNotUrgent": [],
            "UrgentNotImportant": [],
            "NotUrgentNotImportant": []
          }
        }
        """;

        var json2 = $$"""
        {
          "Id": "{{id2}}",
          "Name": "PascalCase Chart 2",
          "CreatedAt": "2026-01-01T00:00:00Z",
          "UpdatedAt": "2026-01-01T00:00:00Z",
          "IsReadOnly": false,
          "Quadrants": {
            "UrgentImportant": [],
            "ImportantNotUrgent": [],
            "UrgentNotImportant": [],
            "NotUrgentNotImportant": []
          }
        }
        """;

        await File.WriteAllTextAsync(Path.Combine(_testDir, $"{id1}.json"), json1);
        await File.WriteAllTextAsync(Path.Combine(_testDir, $"{id2}.json"), json2);

        // Act
        var result = await _service.ListChartsAsync(_ct);

        // Assert
        result.Should().HaveCount(2);
    }

    [Test]
    public async Task ListCharts_WithCorruptedJsonFile_ThrowsJsonException()
    {
        // Arrange - 1 valid chart and 1 corrupted JSON file
        await _service.SaveChartAsync(CreateTestChart("Valid 1"), _ct);
        var corruptedPath = Path.Combine(_testDir, "corrupted.json");
        await File.WriteAllTextAsync(corruptedPath, "{ invalid json syntax ");

        // Act & Assert
        var act = async () => await _service.ListChartsAsync(_ct);
        await act.Should().ThrowAsync<System.Text.Json.JsonException>();
    }

    [Test]
    public async Task ListCharts_IncludesCorrectItemCount()
    {
        // Arrange
        var chart = CreateTestChart("Chart with items");
        chart = chart with
        {
            Quadrants = chart.Quadrants with
            {
                UrgentImportant = chart.Quadrants.UrgentImportant.Add(CreateTestItem("Item 1")).Add(CreateTestItem("Item 2")),
                ImportantNotUrgent = chart.Quadrants.ImportantNotUrgent.Add(CreateTestItem("Item 3")),
            },
        };
        await _service.SaveChartAsync(chart, _ct);

        // Act
        var result = await _service.ListChartsAsync(_ct);

        // Assert
        var loadedChart = result.Should().ContainSingle().Subject;
        var q = loadedChart.Quadrants;
        var itemCount = q.UrgentImportant.Count + q.ImportantNotUrgent.Count + q.UrgentNotImportant.Count + q.NotUrgentNotImportant.Count;
        itemCount.Should().Be(3);
    }

    [Test]
    public async Task GetChart_NonExistent_ReturnsNull()
    {
        // Arrange & Act
        var result = await _service.GetChartAsync(Guid.NewGuid(), _ct);

        // Assert
        result.Should().BeNull();
    }

    [Test]
    public async Task DeleteChart_ExistingChart_ReturnsTrueAndMovesFileToTrash()
    {
        // Arrange
        var chart = CreateTestChart("To Delete");
        await _service.SaveChartAsync(chart, _ct);

        // Act
        var deleted = await _service.DeleteChartAsync(chart.Id, _ct);
        var loaded = await _service.GetChartAsync(chart.Id, _ct);
        var list = await _service.ListChartsAsync(_ct);

        // Assert
        deleted.Should().BeTrue();
        loaded.Should().BeNull();
        list.Should().BeEmpty();

        var trashFilePath = Path.Combine(_testDir, "_trash", $"{chart.Id}.json");
        File.Exists(trashFilePath).Should().BeTrue();
    }

    [Test]
    public async Task DeleteChart_NonExistent_ReturnsFalse()
    {
        // Arrange & Act
        var deleted = await _service.DeleteChartAsync(Guid.NewGuid(), _ct);

        // Assert
        deleted.Should().BeFalse();
    }

    [Test]
    public async Task SaveChart_UpdatesExistingChart()
    {
        // Arrange
        var chart = CreateTestChart("Original");
        await _service.SaveChartAsync(chart, _ct);
        var updated = chart with { Name = "Updated" };

        // Act
        await _service.SaveChartAsync(updated, _ct);
        var loaded = await _service.GetChartAsync(chart.Id, _ct);

        // Assert
        loaded.Should().NotBeNull();
        loaded!.Name.Should().Be("Updated");
    }

    [Test]
    public async Task SaveChart_PreservesQuadrantItems()
    {
        // Arrange
        var chart = CreateTestChart("With Items");
        chart = chart with
        {
            Quadrants = chart.Quadrants with
            {
                UrgentImportant = chart.Quadrants.UrgentImportant.Add(CreateTestItem("Do this now")),
                NotUrgentNotImportant = chart.Quadrants.NotUrgentNotImportant.Add(CreateTestItem("Maybe later")),
            },
        };

        // Act
        await _service.SaveChartAsync(chart, _ct);
        var loaded = await _service.GetChartAsync(chart.Id, _ct);

        // Assert
        loaded.Should().NotBeNull();
        loaded!.Quadrants.UrgentImportant.Should().ContainSingle();
        loaded.Quadrants.UrgentImportant[0].Title.Should().Be("Do this now");
        loaded.Quadrants.NotUrgentNotImportant.Should().ContainSingle();
        loaded.Quadrants.NotUrgentNotImportant[0].Title.Should().Be("Maybe later");
    }

    [Test]
    public async Task SaveChart_PreservesItemStatus()
    {
        // Arrange
        var chart = CreateTestChart("Status Test");
        var item = CreateTestItem("Done item") with { Status = TodoItemStatus.Done };
        chart = chart with
        {
            Quadrants = chart.Quadrants with
            {
                UrgentImportant = chart.Quadrants.UrgentImportant.Add(item),
            },
        };

        // Act
        await _service.SaveChartAsync(chart, _ct);
        var loaded = await _service.GetChartAsync(chart.Id, _ct);

        // Assert
        loaded.Should().NotBeNull();
        loaded!.Quadrants.UrgentImportant[0].Status.Should().Be(TodoItemStatus.Done);
    }

    [Test]
    public async Task SaveChart_TodoItemsAreNotIndented()
    {
        // Arrange
        var chart = CreateTestChart("Compact Items Chart");
        var item1 = CreateTestItem("Task 1");
        var item2 = CreateTestItem("Task 2");
        chart = chart with
        {
            Quadrants = chart.Quadrants with
            {
                UrgentImportant = chart.Quadrants.UrgentImportant.Add(item1).Add(item2),
            },
        };

        // Act
        await _service.SaveChartAsync(chart, _ct);
        var json = await File.ReadAllTextAsync(Path.Combine(_testDir, $"{chart.Id}.json"));

        // Assert
        var lines = json.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);

        var line1 = lines.Single(l => l.Contains("Task 1"));
        var line2 = lines.Single(l => l.Contains("Task 2"));

        line1.Should().Contain($"\"id\":\"{item1.Id}\"");
        line1.Should().Contain("\"title\":\"Task 1\"");
        line2.Should().Contain($"\"id\":\"{item2.Id}\"");
        line2.Should().Contain("\"title\":\"Task 2\"");

        // Ensure item1 line and item2 line are separate lines in the array
        line1.Should().NotBe(line2);
    }

    // --- Helpers ---

    private static Chart CreateTestChart(string name)
    {
        var now = DateTimeOffset.UtcNow;
        return new Chart
        {
            Id = Guid.NewGuid(),
            Name = name,
            CreatedAt = now,
            UpdatedAt = now,
            IsReadOnly = false,
            Quadrants = new Quadrants
            {
                UrgentImportant = ImmutableList<TodoItem>.Empty,
                ImportantNotUrgent = ImmutableList<TodoItem>.Empty,
                UrgentNotImportant = ImmutableList<TodoItem>.Empty,
                NotUrgentNotImportant = ImmutableList<TodoItem>.Empty,
            },
        };
    }

    private static TodoItem CreateTestItem(string title)
    {
        var now = DateTimeOffset.UtcNow;
        return new TodoItem
        {
            Id = Guid.NewGuid(),
            Title = title,
            Status = TodoItemStatus.Active,
            SortOrder = 0,
            CreatedAt = now,
            UpdatedAt = now,
            IsStarted = false,
        };
    }
}


