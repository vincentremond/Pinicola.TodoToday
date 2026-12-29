using System.Collections.Immutable;
using Pinicola.TodoToday.Domain.Models;
using Pinicola.TodoToday.Domain.Models.Monads;
using Pinicola.TodoToday.Infrastructure.Documents.V5;
using Pinicola.TodoToday.Infrastructure.Mappers;
using Pinicola.TodoToday.Infrastructure.Services;
using Pinicola.TodoToday.Infrastructure.Upgraders;

namespace Pinicola.TodoToday.Infrastructure.Tests.Services;

[TestFixture]
public class ChartStorageServiceTests
{
    private string _testDir = null!;
    private Mock<IChartDocumentMigrationPipeline> _migrationPipelineMock = null!;
    private ChartStorageService _service = null!;
    private static readonly CancellationToken _ct = CancellationToken.None;

    [SetUp]
    public void SetUp()
    {
        _testDir = Path.Combine(Path.GetTempPath(), "TodoTodayTests_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(_testDir);
        _migrationPipelineMock = StrictMock.For<IChartDocumentMigrationPipeline>();
        _service = new ChartStorageService(_testDir, _migrationPipelineMock.Object);
    }

    [TearDown]
    public void TearDown()
    {
        _migrationPipelineMock.VerifyAll();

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
        SetupPipelineDeserialize(chart);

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
        var chart1 = CreateTestChart("Chart 1");
        var chart2 = CreateTestChart("Chart 2");
        var chart3 = CreateTestChart("Chart 3");

        await _service.SaveChartAsync(chart1, _ct);
        await _service.SaveChartAsync(chart2, _ct);
        await _service.SaveChartAsync(chart3, _ct);

        SetupPipelineDeserialize(chart1, chart2, chart3);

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

        var doc1 = new ChartDocumentV5
        {
            SchemaVersion = 5,
            Id = id1,
            Name = "PascalCase Chart 1",
            CreatedAt = DateTimeOffset.Parse("2026-01-01T00:00:00Z"),
            UpdatedAt = DateTimeOffset.Parse("2026-01-01T00:00:00Z"),
            IsReadOnly = false,
            Quadrants = new QuadrantsDocumentV5
            {
                UrgentImportant = ImmutableList<TodoItemDocumentV5>.Empty,
                ImportantNotUrgent = ImmutableList<TodoItemDocumentV5>.Empty,
                UrgentNotImportant = ImmutableList<TodoItemDocumentV5>.Empty,
                NotUrgentNotImportant = ImmutableList<TodoItemDocumentV5>.Empty,
                Inbox = ImmutableList<TodoItemDocumentV5>.Empty,
            },
        };
        var doc2 = doc1 with { Id = id2, Name = "PascalCase Chart 2" };

        _migrationPipelineMock.Setup(m => m.DeserializeAndUpgrade(It.Is<string>(s => s.Contains(id1.ToString())))).Returns((doc1, false));
        _migrationPipelineMock.Setup(m => m.DeserializeAndUpgrade(It.Is<string>(s => s.Contains(id2.ToString())))).Returns((doc2, false));

        // Act
        var result = await _service.ListChartsAsync(_ct);

        // Assert
        result.Should().HaveCount(2);
    }

    [Test]
    public async Task ListCharts_WithCorruptedJsonFile_ThrowsJsonException()
    {
        // Arrange - corrupted JSON file
        var corruptedPath = Path.Combine(_testDir, "corrupted.json");
        await File.WriteAllTextAsync(corruptedPath, "{ invalid json syntax ");

        _migrationPipelineMock.Setup(m => m.DeserializeAndUpgrade("{ invalid json syntax "))
            .Throws<System.Text.Json.JsonException>();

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
        SetupPipelineDeserialize(chart);

        // Act
        var result = await _service.ListChartsAsync(_ct);

        // Assert
        var loadedChart = result.Should().ContainSingle().Subject;
        var q = loadedChart.Quadrants;
        var itemCount = q.UrgentImportant.Count + q.ImportantNotUrgent.Count + q.UrgentNotImportant.Count + q.NotUrgentNotImportant.Count + q.Inbox.Count;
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
    public async Task GetChart_WhenUpgraded_RewritesUpgradedJsonToDisk()
    {
        // Arrange
        var chartId = Guid.NewGuid();
        var filePath = Path.Combine(_testDir, $"{chartId}.json");
        await File.WriteAllTextAsync(filePath, "legacy json content");

        var doc = new ChartDocumentV5
        {
            SchemaVersion = 5,
            Id = chartId,
            Name = "Auto-Upgraded Matrix",
            CreatedAt = DateTimeOffset.UtcNow,
            UpdatedAt = null,
            IsReadOnly = false,
            Quadrants = new QuadrantsDocumentV5
            {
                UrgentImportant = ImmutableList<TodoItemDocumentV5>.Empty,
                ImportantNotUrgent = ImmutableList<TodoItemDocumentV5>.Empty,
                UrgentNotImportant = ImmutableList<TodoItemDocumentV5>.Empty,
                NotUrgentNotImportant = ImmutableList<TodoItemDocumentV5>.Empty,
                Inbox = ImmutableList<TodoItemDocumentV5>.Empty,
            },
        };

        _migrationPipelineMock.Setup(m => m.DeserializeAndUpgrade("legacy json content"))
            .Returns((doc, true));

        // Act
        var result = await _service.GetChartAsync(chartId, _ct);

        // Assert
        result.Should().NotBeNull();
        result!.Name.Should().Be("Auto-Upgraded Matrix");

        var savedContent = await File.ReadAllTextAsync(filePath);
        savedContent.Should().Contain("\"schemaVersion\": 5");
        savedContent.Should().Contain("Auto-Upgraded Matrix");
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
        SetupPipelineDeserialize(updated);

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
                Inbox = chart.Quadrants.Inbox.Add(CreateTestItem("In Inbox")),
            },
        };
        SetupPipelineDeserialize(chart);

        // Act
        await _service.SaveChartAsync(chart, _ct);
        var loaded = await _service.GetChartAsync(chart.Id, _ct);

        // Assert
        loaded.Should().NotBeNull();
        loaded!.Quadrants.UrgentImportant.Should().ContainSingle();
        loaded.Quadrants.UrgentImportant[0].Title.Should().Be("Do this now");
        loaded.Quadrants.NotUrgentNotImportant.Should().ContainSingle();
        loaded.Quadrants.NotUrgentNotImportant[0].Title.Should().Be("Maybe later");
        loaded.Quadrants.Inbox.Should().ContainSingle();
        loaded.Quadrants.Inbox[0].Title.Should().Be("In Inbox");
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
        SetupPipelineDeserialize(chart);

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

    [Test]
    public void Constructor_WithNullConfiguration_ThrowsArgumentNullException()
    {
        // Act & Assert
        var act = () => new ChartStorageService((Microsoft.Extensions.Configuration.IConfiguration)null!, _migrationPipelineMock.Object);
        act.Should().Throw<ArgumentNullException>();
    }

    [Test]
    public void Constructor_WithNullPipeline_ThrowsArgumentNullException()
    {
        // Act & Assert
        var act = () => new ChartStorageService(_testDir, null!);
        act.Should().Throw<ArgumentNullException>();
    }

    // --- Helpers ---

    private void SetupPipelineDeserialize(params Chart[] charts)
    {
        foreach (var chart in charts)
        {
            var doc = chart.ToDocument();
            _migrationPipelineMock
                .Setup(m => m.DeserializeAndUpgrade(It.Is<string>(json => json.Contains(chart.Id.ToString()))))
                .Returns((doc, false));
        }
    }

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
                Inbox = ImmutableList<TodoItem>.Empty,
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
            Description = string.Empty,
            DueDate = None.Value,
            Status = TodoItemStatus.Active,
            SortOrder = 0,
            CreatedAt = now,
            UpdatedAt = now,
            IsStarted = false,
        };
    }
}
