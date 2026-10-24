using Pinicola.TodoToday.Infrastructure.Documents.V1;
using Pinicola.TodoToday.Infrastructure.Documents.V2;
using Pinicola.TodoToday.Infrastructure.Upgraders;

namespace Pinicola.TodoToday.Infrastructure.Tests.Upgraders;

[TestFixture]
public class V1ToV2ChartDocumentUpgraderTests
{
    private V1ToV2ChartDocumentUpgrader _upgrader = null!;

    [SetUp]
    public void SetUp()
    {
        _upgrader = new V1ToV2ChartDocumentUpgrader();
    }

    [Test]
    public void Versions_AreCorrect()
    {
        // Assert
        _upgrader.FromVersion.Should().Be(1);
        _upgrader.ToVersion.Should().Be(2);
    }

    [Test]
    public void Upgrade_UpgradesV1ToV2_WithSchemaVersion2()
    {
        // Arrange
        var chartId = Guid.NewGuid();
        var now = DateTimeOffset.UtcNow;
        var v1 = new ChartDocumentV1
        {
            Id = chartId,
            Name = "Legacy Eisenhower Chart",
            CreatedAt = now,
            UpdatedAt = now,
            IsReadOnly = true,
            Quadrants = new QuadrantsDocumentV1
            {
                UrgentImportant =
                [
                    new TodoItemDocumentV1
                    {
                        Id = Guid.NewGuid(),
                        Title = "Important Task",
                        Status = "ACTIVE",
                        SortOrder = 1,
                        CreatedAt = now,
                        UpdatedAt = null,
                        IsStarted = true,
                    }
                ],
                ImportantNotUrgent = [],
                UrgentNotImportant = [],
                NotUrgentNotImportant =
                [
                    new TodoItemDocumentV1
                    {
                        Id = Guid.NewGuid(),
                        Title = "Low Priority",
                        Status = "Postponed",
                        SortOrder = 2,
                        CreatedAt = now,
                        UpdatedAt = null,
                        IsStarted = false,
                    }
                ],
            },
        };

        // Act
        var v2 = _upgrader.Upgrade(v1);

        // Assert
        v2.SchemaVersion.Should().Be(2);
        v2.Id.Should().Be(chartId);
        v2.Name.Should().Be("Legacy Eisenhower Chart");
        v2.CreatedAt.Should().Be(now);
        v2.UpdatedAt.Should().Be(now);
        v2.IsReadOnly.Should().BeTrue();

        v2.Quadrants.UrgentImportant.Should().ContainSingle();
        var urgentItem = v2.Quadrants.UrgentImportant[0];
        urgentItem.Title.Should().Be("Important Task");
        urgentItem.Status.Should().Be("active"); // Normalized to lowercase
        urgentItem.IsStarted.Should().BeTrue();
        urgentItem.SortOrder.Should().Be(1);

        v2.Quadrants.NotUrgentNotImportant.Should().ContainSingle();
        var notUrgentItem = v2.Quadrants.NotUrgentNotImportant[0];
        notUrgentItem.Title.Should().Be("Low Priority");
        notUrgentItem.Status.Should().Be("postponed"); // Normalized to lowercase
        notUrgentItem.IsStarted.Should().BeFalse();
    }

    [Test]
    public void Upgrade_WhenItemIdIsEmpty_GeneratesNewId()
    {
        // Arrange
        var v1 = new ChartDocumentV1
        {
            Id = Guid.NewGuid(),
            Name = "Chart With Empty Item ID",
            CreatedAt = DateTimeOffset.UtcNow,
            Quadrants = new QuadrantsDocumentV1
            {
                UrgentImportant =
                [
                    new TodoItemDocumentV1
                    {
                        Id = Guid.Empty,
                        Title = "Task Without ID",
                    }
                ],
            },
        };

        // Act
        var v2 = _upgrader.Upgrade(v1);

        // Assert
        var item = v2.Quadrants.UrgentImportant.Should().ContainSingle().Subject;
        item.Id.Should().NotBe(Guid.Empty);
    }

    [Test]
    public void Upgrade_WithNullDocument_ThrowsArgumentNullException()
    {
        // Act & Assert
        var act = () => _upgrader.Upgrade(null!);
        act.Should().Throw<ArgumentNullException>();
    }
}
