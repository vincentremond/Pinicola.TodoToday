using System.Collections.Immutable;
using Pinicola.TodoToday.Domain.Models;
using Pinicola.TodoToday.Domain.Models.Monads;
using Pinicola.TodoToday.Infrastructure.Documents.V5;
using Pinicola.TodoToday.Infrastructure.Mappers;

namespace Pinicola.TodoToday.Infrastructure.Tests.Mappers;

[TestFixture]
public class ChartDocumentMapperTests
{
    [Test]
    public void ToDocument_MapsDomainChartToV5Document_WithSchemaVersion5()
    {
        // Arrange
        var chartId = Guid.NewGuid();
        var itemId = Guid.NewGuid();
        var inboxItemId = Guid.NewGuid();
        var now = DateTimeOffset.UtcNow;
        var dueDate = new DateOnly(2026, 12, 31);
        var recurrence = new RecurrenceRule
        {
            Pattern = RecurrencePattern.MonthlyWorkingDayBeforeEnd,
            Interval = 1,
            Offset = 7,
        };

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
                        DueDate = new DueDate
                        {
                            Date = dueDate,
                            Recurrence = recurrence,
                        },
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
                        DueDate = None.Value,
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
        doc.SchemaVersion.Should().Be(5);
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
        docItem.DueDate.Should().NotBeNull();
        docItem.DueDate!.Date.Should().Be(dueDate);
        docItem.DueDate.Recurrence.Should().NotBeNull();
        docItem.DueDate.Recurrence!.Pattern.Should().Be("monthlyWorkingDayBeforeEnd");
        docItem.DueDate.Recurrence.Interval.Should().Be(1);
        docItem.DueDate.Recurrence.Offset.Should().Be(7);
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
    public void ToDomain_MapsV5DocumentToDomainChart()
    {
        // Arrange
        var chartId = Guid.NewGuid();
        var itemId = Guid.NewGuid();
        var now = DateTimeOffset.UtcNow;
        var dueDate = new DateOnly(2026, 6, 15);

        var doc = new ChartDocumentV5
        {
            SchemaVersion = 5,
            Id = chartId,
            Name = "Document Chart",
            CreatedAt = now,
            UpdatedAt = now,
            IsReadOnly = false,
            Quadrants = new QuadrantsDocumentV5
            {
                UrgentImportant =
                [
                    new TodoItemDocumentV5
                    {
                        Id = itemId,
                        Title = "Task B",
                        Description = "Some description",
                        DueDate = new DueDateDocumentV5
                        {
                            Date = dueDate,
                            Recurrence = new RecurrenceRuleDocumentV5
                            {
                                Pattern = "weekly",
                                Interval = 2,
                                Offset = null,
                            },
                        },
                        Status = "postponed",
                        SortOrder = 1,
                        CreatedAt = now,
                        UpdatedAt = now,
                        IsStarted = false,
                    }
                ],
                ImportantNotUrgent = ImmutableList<TodoItemDocumentV5>.Empty,
                UrgentNotImportant = ImmutableList<TodoItemDocumentV5>.Empty,
                NotUrgentNotImportant = ImmutableList<TodoItemDocumentV5>.Empty,
                Inbox = ImmutableList<TodoItemDocumentV5>.Empty,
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
        (domainItem.DueDate is DueDate).Should().BeTrue();
        var domainDue = domainItem.DueDate is DueDate d ? d : throw new InvalidOperationException();
        domainDue.Date.Should().Be(dueDate);
        (domainDue.Recurrence is RecurrenceRule).Should().BeTrue();
        var domainRec = domainDue.Recurrence is RecurrenceRule r ? r : throw new InvalidOperationException();
        domainRec.Pattern.Should().Be(RecurrencePattern.Weekly);
        domainRec.Interval.Should().Be(2);
        domainRec.Offset.Should().BeNull();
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
        var docItem = new TodoItemDocumentV5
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
    public void ToDomainItem_InvalidStatus_ThrowsArgumentOutOfRangeException(string statusStr)
    {
        // Arrange
        var docItem = new TodoItemDocumentV5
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

        // Act & Assert
        var act = () => docItem.ToDomainItem();
        act.Should().Throw<ArgumentOutOfRangeException>();
    }

    [Test]
    public void TodoItemDocumentV5_NullStatus_ThrowsArgumentNullException()
    {
        // Arrange & Act
        var act = () => new TodoItemDocumentV5
        {
            Id = Guid.NewGuid(),
            Title = "Status item",
            Description = string.Empty,
            DueDate = null,
            Status = null!,
            SortOrder = 0,
            CreatedAt = DateTimeOffset.UtcNow,
            UpdatedAt = null,
            IsStarted = false,
        };

        // Assert
        act.Should().Throw<ArgumentNullException>();
    }
}
