using System.Collections.Immutable;
using Pinicola.TodoToday.Domain.Models;
using Pinicola.TodoToday.Infrastructure.Documents.V4;
using Pinicola.TodoToday.Infrastructure.Mappers;

namespace Pinicola.TodoToday.Infrastructure.Tests.Mappers;

[TestFixture]
public class ChartDocumentMapperTests
{
    [Test]
    public void ToDocument_MapsDomainChartToV4Document_WithSchemaVersion4()
    {
        // Arrange
        var chartId = Guid.NewGuid();
        var itemId = Guid.NewGuid();
        var inboxItemId = Guid.NewGuid();
        var now = DateTimeOffset.UtcNow;
        var dueDate = new DateOnly(2026, 12, 31);

        var chart = new Chart
        {
            Id = chartId,
            Name = "Domain Chart",
            CreatedAt = now,
            UpdatedAt = now,
            IsReadOnly = true,
            Quadrants = new Quadrants
            {
                UrgentImportant =
                [
                    new TodoItem
                    {
                        Id = itemId,
                        Title = "Task A",
                        Description = "Detailed notes for Task A",
                        DueDate = dueDate,
                        Status = TodoItemStatus.Done,
                        SortOrder = 3,
                        CreatedAt = now,
                        UpdatedAt = now,
                        IsStarted = true,
                    }
                ],
                ImportantNotUrgent = ImmutableList<TodoItem>.Empty,
                UrgentNotImportant = ImmutableList<TodoItem>.Empty,
                NotUrgentNotImportant = ImmutableList<TodoItem>.Empty,
                Inbox =
                [
                    new TodoItem
                    {
                        Id = inboxItemId,
                        Title = "Inbox Task",
                        Description = string.Empty,
                        DueDate = null,
                        Status = TodoItemStatus.Active,
                        SortOrder = 0,
                        CreatedAt = now,
                        UpdatedAt = now,
                        IsStarted = false,
                    }
                ],
            },
        };

        // Act
        var doc = ChartDocumentMapper.ToDocument(chart);

        // Assert
        doc.SchemaVersion.Should().Be(4);
        doc.Id.Should().Be(chartId);
        doc.Name.Should().Be("Domain Chart");
        doc.CreatedAt.Should().Be(now);
        doc.UpdatedAt.Should().Be(now);
        doc.IsReadOnly.Should().BeTrue();

        doc.Quadrants.UrgentImportant.Should().ContainSingle();
        var docItem = doc.Quadrants.UrgentImportant[0];
        docItem.Id.Should().Be(itemId);
        docItem.Title.Should().Be("Task A");
        docItem.Description.Should().Be("Detailed notes for Task A");
        docItem.DueDate.Should().Be(dueDate);
        docItem.Status.Should().Be("done");
        docItem.SortOrder.Should().Be(3);
        docItem.IsStarted.Should().BeTrue();

        doc.Quadrants.Inbox.Should().ContainSingle();
        doc.Quadrants.Inbox[0].Id.Should().Be(inboxItemId);
        doc.Quadrants.Inbox[0].Title.Should().Be("Inbox Task");
        doc.Quadrants.Inbox[0].Description.Should().BeEmpty();
        doc.Quadrants.Inbox[0].DueDate.Should().BeNull();
    }

    [Test]
    public void ToDomain_MapsV4DocumentToDomainChart()
    {
        // Arrange
        var chartId = Guid.NewGuid();
        var itemId = Guid.NewGuid();
        var now = DateTimeOffset.UtcNow;
        var dueDate = new DateOnly(2026, 6, 15);

        var doc = new ChartDocumentV4
        {
            SchemaVersion = 4,
            Id = chartId,
            Name = "Document Chart",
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
                        Title = "Task B",
                        Description = "Some description",
                        DueDate = dueDate,
                        Status = "postponed",
                        SortOrder = 1,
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
        var domainChart = ChartDocumentMapper.ToDomain(doc);

        // Assert
        domainChart.Id.Should().Be(chartId);
        domainChart.Name.Should().Be("Document Chart");
        domainChart.CreatedAt.Should().Be(now);
        domainChart.UpdatedAt.Should().Be(now);
        domainChart.IsReadOnly.Should().BeFalse();

        domainChart.Quadrants.UrgentImportant.Should().ContainSingle();
        var domainItem = domainChart.Quadrants.UrgentImportant[0];
        domainItem.Id.Should().Be(itemId);
        domainItem.Title.Should().Be("Task B");
        domainItem.Description.Should().Be("Some description");
        domainItem.DueDate.Should().Be(dueDate);
        domainItem.Status.Should().Be(TodoItemStatus.Postponed);
        domainItem.SortOrder.Should().Be(1);
        domainItem.IsStarted.Should().BeFalse();
        domainChart.Quadrants.Inbox.Should().BeEmpty();
    }

    [TestCase("done", TodoItemStatus.Done)]
    [TestCase("cancelled", TodoItemStatus.Cancelled)]
    [TestCase("postponed", TodoItemStatus.Postponed)]
    [TestCase("active", TodoItemStatus.Active)]
    public void ToDomainItem_StatusMapping_MapsCorrectly(string statusStr, TodoItemStatus expectedStatus)
    {
        // Arrange
        var docItem = new TodoItemDocumentV4
        {
            Id = Guid.NewGuid(),
            Title = "Status item",
            Description = string.Empty,
            DueDate = null,
            Status = statusStr,
            SortOrder = 0,
            CreatedAt = DateTimeOffset.UtcNow,
            UpdatedAt = null,
            IsStarted = false,
        };

        // Act
        var domainItem = docItem.ToDomainItem();

        // Assert
        domainItem.Status.Should().Be(expectedStatus);
    }

    [TestCase("UNKNOWN")]
    [TestCase("")]
    [TestCase(null)]
    public void ToDomainItem_InvalidStatus_ThrowsArgumentOutOfRangeException(string? statusStr)
    {
        // Arrange
        var docItem = new TodoItemDocumentV4
        {
            Id = Guid.NewGuid(),
            Title = "Status item",
            Description = string.Empty,
            DueDate = null,
            Status = statusStr!,
            SortOrder = 0,
            CreatedAt = DateTimeOffset.UtcNow,
            UpdatedAt = null,
            IsStarted = false,
        };

        // Act & Assert
        var act = () => docItem.ToDomainItem();
        act.Should().Throw<ArgumentOutOfRangeException>();
    }
}
