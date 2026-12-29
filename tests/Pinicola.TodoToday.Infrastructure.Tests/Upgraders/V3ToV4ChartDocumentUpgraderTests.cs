using System.Collections.Immutable;
using Pinicola.TodoToday.Infrastructure.Documents.V3;
using Pinicola.TodoToday.Infrastructure.Upgraders;

namespace Pinicola.TodoToday.Infrastructure.Tests.Upgraders;

[TestFixture]
public class V3ToV4ChartDocumentUpgraderTests
{
    private V3ToV4ChartDocumentUpgrader _upgrader = null!;

    [SetUp]
    public void SetUp()
    {
        _upgrader = new V3ToV4ChartDocumentUpgrader();
    }

    [Test]
    public void Versions_AreCorrect()
    {
        // Assert
        _upgrader.FromVersion.Should().Be(3);
        _upgrader.ToVersion.Should().Be(4);
    }

    [Test]
    public void Upgrade_UpgradesV3ToV4_WithSchemaVersion4AndDefaultDescriptionAndNullDueDate()
    {
        // Arrange
        var chartId = Guid.NewGuid();
        var itemId = Guid.NewGuid();
        var inboxItemId = Guid.NewGuid();
        var now = DateTimeOffset.UtcNow;
        var v3 = new ChartDocumentV3
        {
            SchemaVersion = 3,
            Id = chartId,
            Name = "V3 Eisenhower Chart",
            CreatedAt = now,
            UpdatedAt = now,
            IsReadOnly = true,
            Quadrants = new QuadrantsDocumentV3
            {
                UrgentImportant =
                [
                    new TodoItemDocumentV3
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
                ImportantNotUrgent = ImmutableList<TodoItemDocumentV3>.Empty,
                UrgentNotImportant = ImmutableList<TodoItemDocumentV3>.Empty,
                NotUrgentNotImportant = ImmutableList<TodoItemDocumentV3>.Empty,
                Inbox =
                [
                    new TodoItemDocumentV3
                    {
                        Id = inboxItemId,
                        Title = "Inbox Task",
                        Status = "active",
                        SortOrder = 0,
                        CreatedAt = now,
                        UpdatedAt = now,
                        IsStarted = false,
                    }
                ],
            },
        };

        // Act
        var v4 = _upgrader.Upgrade(v3);

        // Assert
        v4.SchemaVersion.Should().Be(4);
        v4.Id.Should().Be(chartId);
        v4.Name.Should().Be("V3 Eisenhower Chart");
        v4.CreatedAt.Should().Be(now);
        v4.UpdatedAt.Should().Be(now);
        v4.IsReadOnly.Should().BeTrue();

        v4.Quadrants.UrgentImportant.Should().ContainSingle();
        var urgentItem = v4.Quadrants.UrgentImportant[0];
        urgentItem.Id.Should().Be(itemId);
        urgentItem.Title.Should().Be("Important Task");
        urgentItem.Description.Should().BeEmpty();
        urgentItem.DueDate.Should().BeNull();
        urgentItem.Status.Should().Be("active");
        urgentItem.IsStarted.Should().BeTrue();
        urgentItem.SortOrder.Should().Be(1);

        v4.Quadrants.Inbox.Should().ContainSingle();
        var inboxItem = v4.Quadrants.Inbox[0];
        inboxItem.Id.Should().Be(inboxItemId);
        inboxItem.Title.Should().Be("Inbox Task");
        inboxItem.Description.Should().BeEmpty();
        inboxItem.DueDate.Should().BeNull();
    }

    [Test]
    public void Upgrade_WithNullDocument_ThrowsArgumentNullException()
    {
        // Act & Assert
        var act = () => _upgrader.Upgrade(null!);
        act.Should().Throw<ArgumentNullException>();
    }
}
