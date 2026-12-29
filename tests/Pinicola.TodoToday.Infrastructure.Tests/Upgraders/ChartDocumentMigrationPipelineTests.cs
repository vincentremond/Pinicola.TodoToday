using System.Text.Json;
using Pinicola.TodoToday.Infrastructure.Upgraders;

namespace Pinicola.TodoToday.Infrastructure.Tests.Upgraders;

[TestFixture]
public class ChartDocumentMigrationPipelineTests
{
    private ChartDocumentMigrationPipeline _pipeline = null!;

    [SetUp]
    public void SetUp()
    {
        _pipeline = new ChartDocumentMigrationPipeline(
            new V1ToV2ChartDocumentUpgrader(),
            new V2ToV3ChartDocumentUpgrader(),
            new V3ToV4ChartDocumentUpgrader(),
            new V4ToV5ChartDocumentUpgrader());
    }

    [Test]
    public void CurrentVersion_Is5()
    {
        // Assert
        _pipeline.CurrentVersion.Should().Be(5);
    }

    [Test]
    public void DeserializeAndUpgrade_LegacyUnversionedJson_UpgradesToV5AndSetsWasUpgradedTrue()
    {
        // Arrange - Unversioned JSON without schemaVersion or version field
        var chartId = Guid.NewGuid();
        var itemId = Guid.NewGuid();
        var legacyJson = $$"""
        {
            "id": "{{chartId}}",
            "name": "Legacy Unversioned Matrix",
            "createdAt": "2026-01-15T10:00:00Z",
            "updatedAt": "2026-01-15T11:00:00Z",
            "isReadOnly": false,
            "quadrants": {
                "urgentImportant": [
                    {
                        "id": "{{itemId}}",
                        "createdAt": "2026-01-15T10:05:00Z",
                        "updatedAt": null,
                        "sortOrder": 0,
                        "title": "Migrate Me",
                        "status": "Active",
                        "isStarted": true
                    }
                ],
                "importantNotUrgent": [],
                "urgentNotImportant": [],
                "notUrgentNotImportant": []
            }
        }
        """;

        // Act
        var (document, wasUpgraded) = _pipeline.DeserializeAndUpgrade(legacyJson);

        // Assert
        wasUpgraded.Should().BeTrue();
        document.SchemaVersion.Should().Be(5);
        document.Id.Should().Be(chartId);
        document.Name.Should().Be("Legacy Unversioned Matrix");
        document.Quadrants.UrgentImportant.Should().ContainSingle();
        var item = document.Quadrants.UrgentImportant[0];
        item.Id.Should().Be(itemId);
        item.Title.Should().Be("Migrate Me");
        item.Description.Should().BeEmpty();
        item.DueDate.Should().BeNull();
        item.Status.Should().Be("active");
        item.IsStarted.Should().BeTrue();
        document.Quadrants.Inbox.Should().BeEmpty();
    }

    [Test]
    public void DeserializeAndUpgrade_ExplicitVersion1Json_UpgradesToV5AndSetsWasUpgradedTrue()
    {
        // Arrange
        var chartId = Guid.NewGuid();
        var jsonWithVersion1 = $$"""
        {
            "schemaVersion": 1,
            "id": "{{chartId}}",
            "name": "Explicit V1 Chart",
            "createdAt": "2026-01-15T10:00:00Z",
            "updatedAt": null,
            "isReadOnly": false,
            "quadrants": {
                "urgentImportant": [],
                "importantNotUrgent": [],
                "urgentNotImportant": [],
                "notUrgentNotImportant": []
            }
        }
        """;

        // Act
        var (document, wasUpgraded) = _pipeline.DeserializeAndUpgrade(jsonWithVersion1);

        // Assert
        wasUpgraded.Should().BeTrue();
        document.SchemaVersion.Should().Be(5);
        document.Id.Should().Be(chartId);
        document.Name.Should().Be("Explicit V1 Chart");
        document.Quadrants.Inbox.Should().BeEmpty();
    }

    [Test]
    public void DeserializeAndUpgrade_Version2Json_UpgradesToV5AndSetsWasUpgradedTrue()
    {
        // Arrange
        var chartId = Guid.NewGuid();
        var v2Json = $$"""
        {
            "schemaVersion": 2,
            "id": "{{chartId}}",
            "name": "Modern V2 Chart",
            "createdAt": "2026-02-01T10:00:00Z",
            "updatedAt": "2026-02-01T12:00:00Z",
            "isReadOnly": true,
            "quadrants": {
                "urgentImportant": [],
                "importantNotUrgent": [],
                "urgentNotImportant": [],
                "notUrgentNotImportant": []
            }
        }
        """;

        // Act
        var (document, wasUpgraded) = _pipeline.DeserializeAndUpgrade(v2Json);

        // Assert
        wasUpgraded.Should().BeTrue();
        document.SchemaVersion.Should().Be(5);
        document.Id.Should().Be(chartId);
        document.Name.Should().Be("Modern V2 Chart");
        document.IsReadOnly.Should().BeTrue();
        document.Quadrants.Inbox.Should().BeEmpty();
    }

    [Test]
    public void DeserializeAndUpgrade_Version3Json_UpgradesToV5AndSetsWasUpgradedTrue()
    {
        // Arrange
        var chartId = Guid.NewGuid();
        var v3Json = $$"""
        {
            "schemaVersion": 3,
            "id": "{{chartId}}",
            "name": "Modern V3 Chart",
            "createdAt": "2026-02-01T10:00:00Z",
            "updatedAt": "2026-02-01T12:00:00Z",
            "isReadOnly": true,
            "quadrants": {
                "urgentImportant": [],
                "importantNotUrgent": [],
                "urgentNotImportant": [],
                "notUrgentNotImportant": [],
                "inbox": []
            }
        }
        """;

        // Act
        var (document, wasUpgraded) = _pipeline.DeserializeAndUpgrade(v3Json);

        // Assert
        wasUpgraded.Should().BeTrue();
        document.SchemaVersion.Should().Be(5);
        document.Id.Should().Be(chartId);
        document.Name.Should().Be("Modern V3 Chart");
        document.IsReadOnly.Should().BeTrue();
        document.Quadrants.Inbox.Should().BeEmpty();
    }

    [Test]
    public void DeserializeAndUpgrade_Version4Json_UpgradesToV5AndSetsWasUpgradedTrue()
    {
        // Arrange
        var chartId = Guid.NewGuid();
        var itemId = Guid.NewGuid();
        var v4Json = $$"""
        {
            "schemaVersion": 4,
            "id": "{{chartId}}",
            "name": "Modern V4 Chart",
            "createdAt": "2026-02-01T10:00:00Z",
            "updatedAt": "2026-02-01T12:00:00Z",
            "isReadOnly": false,
            "quadrants": {
                "urgentImportant": [
                    {
                        "id": "{{itemId}}",
                        "createdAt": "2026-02-01T10:05:00Z",
                        "updatedAt": null,
                        "sortOrder": 0,
                        "title": "V4 Task",
                        "description": "Task notes",
                        "dueDate": "2026-12-31",
                        "status": "active",
                        "isStarted": false
                    }
                ],
                "importantNotUrgent": [],
                "urgentNotImportant": [],
                "notUrgentNotImportant": [],
                "inbox": []
            }
        }
        """;

        // Act
        var (document, wasUpgraded) = _pipeline.DeserializeAndUpgrade(v4Json);

        // Assert
        wasUpgraded.Should().BeTrue();
        document.SchemaVersion.Should().Be(5);
        document.Id.Should().Be(chartId);
        document.Name.Should().Be("Modern V4 Chart");
        document.Quadrants.UrgentImportant.Should().ContainSingle();
        document.Quadrants.UrgentImportant[0].Description.Should().Be("Task notes");
        document.Quadrants.UrgentImportant[0].DueDate.Should().NotBeNull();
        document.Quadrants.UrgentImportant[0].DueDate!.Date.Should().Be(new DateOnly(2026, 12, 31));
        document.Quadrants.UrgentImportant[0].DueDate!.Recurrence.Should().BeNull();
    }

    [Test]
    public void DeserializeAndUpgrade_Version5Json_ReturnsV5AndSetsWasUpgradedFalse()
    {
        // Arrange
        var chartId = Guid.NewGuid();
        var itemId = Guid.NewGuid();
        var v5Json = $$"""
        {
            "schemaVersion": 5,
            "id": "{{chartId}}",
            "name": "Modern V5 Chart",
            "createdAt": "2026-02-01T10:00:00Z",
            "updatedAt": "2026-02-01T12:00:00Z",
            "isReadOnly": false,
            "quadrants": {
                "urgentImportant": [
                    {
                        "id": "{{itemId}}",
                        "createdAt": "2026-02-01T10:05:00Z",
                        "updatedAt": null,
                        "sortOrder": 0,
                        "title": "V5 Task",
                        "description": "Recurring task",
                        "dueDate": { "date": "2026-12-31", "recurrence": { "pattern": "weekly", "interval": 2, "offset": null } },
                        "status": "active",
                        "isStarted": false
                    }
                ],
                "importantNotUrgent": [],
                "urgentNotImportant": [],
                "notUrgentNotImportant": [],
                "inbox": []
            }
        }
        """;

        // Act
        var (document, wasUpgraded) = _pipeline.DeserializeAndUpgrade(v5Json);

        // Assert
        wasUpgraded.Should().BeFalse();
        document.SchemaVersion.Should().Be(5);
        document.Quadrants.UrgentImportant.Should().ContainSingle();
        document.Quadrants.UrgentImportant[0].DueDate.Should().NotBeNull();
        document.Quadrants.UrgentImportant[0].DueDate!.Date.Should().Be(new DateOnly(2026, 12, 31));
        document.Quadrants.UrgentImportant[0].DueDate!.Recurrence.Should().NotBeNull();
        document.Quadrants.UrgentImportant[0].DueDate!.Recurrence!.Pattern.Should().Be("weekly");
        document.Quadrants.UrgentImportant[0].DueDate!.Recurrence!.Interval.Should().Be(2);
    }

    [Test]
    public void DeserializeAndUpgrade_UnsupportedFutureVersion_ThrowsNotSupportedException()
    {
        // Arrange
        var futureJson = """
        {
            "schemaVersion": 99,
            "id": "11111111-1111-1111-1111-111111111111",
            "name": "Future Chart"
        }
        """;

        // Act & Assert
        var act = () => _pipeline.DeserializeAndUpgrade(futureJson);
        act.Should().Throw<NotSupportedException>()
            .WithMessage("*schema version 99 is not supported*");
    }

    [Test]
    public void DeserializeAndUpgrade_InvalidVersion_ThrowsInvalidOperationException()
    {
        // Arrange
        var invalidJson = """
        {
            "schemaVersion": 0,
            "id": "11111111-1111-1111-1111-111111111111",
            "name": "Zero Version"
        }
        """;

        // Act & Assert
        var act = () => _pipeline.DeserializeAndUpgrade(invalidJson);
        act.Should().Throw<InvalidOperationException>()
            .WithMessage("*Invalid document schema version: 0*");
    }

    [Test]
    public void DeserializeAndUpgrade_CorruptedJson_ThrowsJsonException()
    {
        // Arrange
        var brokenJson = "{ this is not valid json }";

        // Act & Assert
        var act = () => _pipeline.DeserializeAndUpgrade(brokenJson);
        act.Should().Throw<JsonException>();
    }

    [Test]
    public void Constructor_WithNullUpgrader_ThrowsArgumentNullException()
    {
        // Act & Assert
        var act1 = () => new ChartDocumentMigrationPipeline(null!, new V2ToV3ChartDocumentUpgrader(), new V3ToV4ChartDocumentUpgrader(), new V4ToV5ChartDocumentUpgrader());
        act1.Should().Throw<ArgumentNullException>();

        var act2 = () => new ChartDocumentMigrationPipeline(new V1ToV2ChartDocumentUpgrader(), null!, new V3ToV4ChartDocumentUpgrader(), new V4ToV5ChartDocumentUpgrader());
        act2.Should().Throw<ArgumentNullException>();

        var act3 = () => new ChartDocumentMigrationPipeline(new V1ToV2ChartDocumentUpgrader(), new V2ToV3ChartDocumentUpgrader(), null!, new V4ToV5ChartDocumentUpgrader());
        act3.Should().Throw<ArgumentNullException>();

        var act4 = () => new ChartDocumentMigrationPipeline(new V1ToV2ChartDocumentUpgrader(), new V2ToV3ChartDocumentUpgrader(), new V3ToV4ChartDocumentUpgrader(), null!);
        act4.Should().Throw<ArgumentNullException>();
    }
}
