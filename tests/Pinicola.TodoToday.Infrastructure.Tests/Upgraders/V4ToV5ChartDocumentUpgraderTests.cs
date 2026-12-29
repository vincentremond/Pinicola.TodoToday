using System.Collections.Immutable;
using Pinicola.TodoToday.Infrastructure.Documents.V4;
using Pinicola.TodoToday.Infrastructure.Upgraders;

namespace Pinicola.TodoToday.Infrastructure.Tests.Upgraders;

[TestFixture]
public class V4ToV5ChartDocumentUpgraderTests
{
    private V4ToV5ChartDocumentUpgrader _upgrader = null!;

    [SetUp]
    public void SetUp()
    {
        _upgrader = new V4ToV5ChartDocumentUpgrader();
    }

    [Test]
    public void Versions_AreCorrect()
    {
        // Assert
        _upgrader.FromVersion.Should().Be(4);
        _upgrader.ToVersion.Should().Be(5);
    }

    [Test]
    public void Upgrade_UpgradesV4ToV5_WithSchemaVersion5AndNullRecurrence()
    {
        // Arrange
        var chartId = Guid.NewGuid();
        var itemId = Guid.NewGuid();
        var now = DateTimeOffset.UtcNow;
        var dueDate = new DateOnly(2026, 12, 31);
        var v4 = new ChartDocumentV4
        {
            SchemaVersion = 4,
            Id = chartId,
            Name = "V4 Eisenhower Chart",
            CreatedAt = now,
            UpdatedAt = now,
            IsReadOnly = false,
            Quadrants = new QuadrantsDocumentV4
            {
                UrgentImportant =
                [
                    new TodoItemDocumentV4
                    {
                        Id = itemId,
                        Title = "Important Task",
                        Description = "Some notes",
                        DueDate = dueDate,
                        Status = "active",
                        SortOrder = 0,
                        CreatedAt = now,
                        UpdatedAt = now,
                        IsStarted = false,
                    }
                ],
                ImportantNotUrgent = ImmutableList<TodoItemDocumentV4>.Empty,
                UrgentNotImportant = ImmutableList<TodoItemDocumentV4>.Empty,
                NotUrgentNotImportant = ImmutableList<TodoItemDocumentV4>.Empty,
                Inbox = ImmutableList<TodoItemDocumentV4>.Empty,
            },
        };

        // Act
        var v5 = _upgrader.Upgrade(v4);

        // Assert
        v5.SchemaVersion.Should().Be(5);
        v5.Id.Should().Be(chartId);
        v5.Quadrants.UrgentImportant.Should().ContainSingle();
        var item = v5.Quadrants.UrgentImportant[0];
        item.Id.Should().Be(itemId);
        item.Title.Should().Be("Important Task");
        item.Description.Should().Be("Some notes");
        item.DueDate.Should().NotBeNull();
        item.DueDate!.Date.Should().Be(dueDate);
        item.DueDate.Recurrence.Should().BeNull();
    }

    [Test]
    public void Upgrade_WithNullDocument_ThrowsArgumentNullException()
    {
        // Act & Assert
        var act = () => _upgrader.Upgrade(null!);
        act.Should().Throw<ArgumentNullException>();
    }
}
