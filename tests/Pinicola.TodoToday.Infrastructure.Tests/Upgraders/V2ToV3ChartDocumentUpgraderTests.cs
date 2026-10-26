using System.Collections.Immutable;
using Pinicola.TodoToday.Infrastructure.Documents.V2;
using Pinicola.TodoToday.Infrastructure.Upgraders;

namespace Pinicola.TodoToday.Infrastructure.Tests.Upgraders;

[TestFixture]
public class V2ToV3ChartDocumentUpgraderTests
{
    private V2ToV3ChartDocumentUpgrader _upgrader = null!;

    [SetUp]
    public void SetUp()
    {
        _upgrader = new V2ToV3ChartDocumentUpgrader();
    }

    [Test]
    public void Versions_AreCorrect()
    {
        // Assert
        _upgrader.FromVersion.Should().Be(2);
        _upgrader.ToVersion.Should().Be(3);
    }

    [Test]
    public void Upgrade_UpgradesV2ToV3_WithSchemaVersion3AndEmptyInbox()
    {
        // Arrange
        var chartId = Guid.NewGuid();
        var itemId = Guid.NewGuid();
        var now = DateTimeOffset.UtcNow;
        var v2 = new ChartDocumentV2
        {
            SchemaVersion = 2,
            Id = chartId,
            Name = "V2 Eisenhower Chart",
            CreatedAt = now,
            UpdatedAt = now,
            IsReadOnly = true,
            Quadrants = new QuadrantsDocumentV2
            {
                UrgentImportant =
                [
                    new TodoItemDocumentV2
                    {
                        Id = itemId,
                        Title = "Important Task",
                        Status = "active",
                        SortOrder = 1,
                        CreatedAt = now,
                        UpdatedAt = null,
                        IsStarted = true,
                    }
                ],
                ImportantNotUrgent = ImmutableList<TodoItemDocumentV2>.Empty,
                UrgentNotImportant = ImmutableList<TodoItemDocumentV2>.Empty,
                NotUrgentNotImportant = ImmutableList<TodoItemDocumentV2>.Empty,
            },
        };

        // Act
        var v3 = _upgrader.Upgrade(v2);

        // Assert
        v3.SchemaVersion.Should().Be(3);
        v3.Id.Should().Be(chartId);
        v3.Name.Should().Be("V2 Eisenhower Chart");
        v3.CreatedAt.Should().Be(now);
        v3.UpdatedAt.Should().Be(now);
        v3.IsReadOnly.Should().BeTrue();

        v3.Quadrants.UrgentImportant.Should().ContainSingle();
        var urgentItem = v3.Quadrants.UrgentImportant[0];
        urgentItem.Id.Should().Be(itemId);
        urgentItem.Title.Should().Be("Important Task");
        urgentItem.Status.Should().Be("active");
        urgentItem.IsStarted.Should().BeTrue();
        urgentItem.SortOrder.Should().Be(1);

        v3.Quadrants.Inbox.Should().BeEmpty();
    }

    [Test]
    public void Upgrade_WithNullDocument_ThrowsArgumentNullException()
    {
        // Act & Assert
        var act = () => _upgrader.Upgrade(null!);
        act.Should().Throw<ArgumentNullException>();
    }
}
