using System.Collections.Immutable;
using Pinicola.TodoToday.Domain.Models;
using Pinicola.TodoToday.Infrastructure.Documents.V2;
using Pinicola.TodoToday.Infrastructure.Mappers;

namespace Pinicola.TodoToday.Infrastructure.Tests.Mappers;

[TestFixture]
public class ChartDocumentMapperTests
{
    [Test]
    public void ToDocument_MapsDomainChartToV2Document_WithSchemaVersion2()
    {
        // Arrange
        var chartId = Guid.NewGuid();
        var itemId = Guid.NewGuid();
        var now = DateTimeOffset.UtcNow;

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
            },
        };

        // Act
        var doc = ChartDocumentMapper.ToDocument(chart);

        // Assert
        doc.SchemaVersion.Should().Be(2);
        doc.Id.Should().Be(chartId);
        doc.Name.Should().Be("Domain Chart");
        doc.CreatedAt.Should().Be(now);
        doc.UpdatedAt.Should().Be(now);
        doc.IsReadOnly.Should().BeTrue();

        doc.Quadrants.UrgentImportant.Should().ContainSingle();
        var docItem = doc.Quadrants.UrgentImportant[0];
        docItem.Id.Should().Be(itemId);
        docItem.Title.Should().Be("Task A");
        docItem.Status.Should().Be("done");
        docItem.SortOrder.Should().Be(3);
        docItem.IsStarted.Should().BeTrue();
    }

    [Test]
    public void ToDomain_MapsV2DocumentToDomainChart()
    {
        // Arrange
        var chartId = Guid.NewGuid();
        var itemId = Guid.NewGuid();
        var now = DateTimeOffset.UtcNow;

        var doc = new ChartDocumentV2
        {
            SchemaVersion = 2,
            Id = chartId,
            Name = "Document Chart",
            CreatedAt = now,
            UpdatedAt = now,
            IsReadOnly = false,
            Quadrants = new QuadrantsDocumentV2
            {
                UrgentImportant =
                [
                    new TodoItemDocumentV2
                    {
                        Id = itemId,
                        Title = "Task B",
                        Status = "postponed",
                        SortOrder = 1,
                        CreatedAt = now,
                        UpdatedAt = now,
                        IsStarted = false,
                    }
                ],
                ImportantNotUrgent = ImmutableList<TodoItemDocumentV2>.Empty,
                UrgentNotImportant = ImmutableList<TodoItemDocumentV2>.Empty,
                NotUrgentNotImportant = ImmutableList<TodoItemDocumentV2>.Empty,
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
        domainItem.Status.Should().Be(TodoItemStatus.Postponed);
        domainItem.SortOrder.Should().Be(1);
        domainItem.IsStarted.Should().BeFalse();
    }

    [TestCase("done", TodoItemStatus.Done)]
    [TestCase("cancelled", TodoItemStatus.Cancelled)]
    [TestCase("postponed", TodoItemStatus.Postponed)]
    [TestCase("active", TodoItemStatus.Active)]
    public void ToDomainItem_StatusMapping_MapsCorrectly(string statusStr, TodoItemStatus expectedStatus)
    {
        // Arrange
        var docItem = new TodoItemDocumentV2
        {
            Id = Guid.NewGuid(),
            Title = "Status item",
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
        var docItem = new TodoItemDocumentV2
        {
            Id = Guid.NewGuid(),
            Title = "Status item",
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
