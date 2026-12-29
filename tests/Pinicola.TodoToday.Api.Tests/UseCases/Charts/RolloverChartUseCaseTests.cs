using System.Collections.Immutable;
using Pinicola.TodoToday.Domain.Models;
using Pinicola.TodoToday.Domain.Models.Monads;
using Pinicola.TodoToday.Domain.Services;
using Pinicola.TodoToday.Domain.UseCases.Charts;

namespace Pinicola.TodoToday.Api.Tests.UseCases.Charts;

[TestFixture]
public class RolloverChartUseCaseTests
{
    [Test]
    public async Task ExecuteAsync_DoneRecurringTask_CreatesNextOccurrenceInNewChartAndKeepsCompletedInSource()
    {
        // Arrange
        var storageMock = StrictMock.For<IChartStorageService>();
        var sut = new RolloverChartUseCase(storageMock.Object);
        var chartId = Guid.NewGuid();
        var now = DateTimeOffset.UtcNow;

        var recurringRule = new RecurrenceRule
        {
            Pattern = RecurrencePattern.MonthlyWorkingDayBeforeEnd,
            Interval = 1,
            Offset = 7,
        };

        var recurringDone = new TodoItem
        {
            Id = Guid.NewGuid(),
            Title = "Monthly payroll",
            Description = "Submit hours",
            DueDate = new DueDate
            {
                Date = new DateOnly(2026, 12, 23),
                Recurrence = recurringRule,
            },
            Status = TodoItemStatus.Done,
            SortOrder = 0,
            CreatedAt = now,
            UpdatedAt = now,
            IsStarted = false,
        };

        var normalDone = new TodoItem
        {
            Id = Guid.NewGuid(),
            Title = "One-off task",
            Description = string.Empty,
            DueDate = new DueDate
            {
                Date = new DateOnly(2026, 12, 29),
                Recurrence = None.Value,
            },
            Status = TodoItemStatus.Done,
            SortOrder = 1,
            CreatedAt = now,
            UpdatedAt = now,
            IsStarted = false,
        };

        var postponedItem = new TodoItem
        {
            Id = Guid.NewGuid(),
            Title = "Postponed task",
            Description = string.Empty,
            DueDate = new DueDate
            {
                Date = new DateOnly(2026, 12, 30),
                Recurrence = new RecurrenceRule { Pattern = RecurrencePattern.Daily, Interval = 1, Offset = null },
            },
            Status = TodoItemStatus.Postponed,
            SortOrder = 2,
            CreatedAt = now,
            UpdatedAt = now,
            IsStarted = true,
        };

        var sourceChart = new Chart
        {
            Id = chartId,
            Name = "2026-12-29",
            CreatedAt = now,
            UpdatedAt = now,
            IsReadOnly = false,
            Quadrants = new Quadrants
            {
                UrgentImportant = ImmutableList.Create(recurringDone, normalDone, postponedItem),
                ImportantNotUrgent = ImmutableList<TodoItem>.Empty,
                UrgentNotImportant = ImmutableList<TodoItem>.Empty,
                NotUrgentNotImportant = ImmutableList<TodoItem>.Empty,
                Inbox = ImmutableList<TodoItem>.Empty,
            },
        };

        var savedCharts = new List<Chart>();
        storageMock.Setup(s => s.GetChartAsync(chartId, CancellationToken.None)).ReturnsAsync(sourceChart);
        storageMock.Setup(s => s.SaveChartAsync(It.IsAny<Chart>(), CancellationToken.None))
            .Callback<Chart, CancellationToken>((c, _) => savedCharts.Add(c))
            .ReturnsAsync((Chart c, CancellationToken _) => c);

        // Act
        var result = await sut.ExecuteAsync(chartId, CancellationToken.None);

        // Assert
        (result is RolloverChartResult.Success).Should().BeTrue();
        var newChart = result is RolloverChartResult.Success(var createdChart)
            ? createdChart
            : throw new InvalidOperationException("Expected Success");

        savedCharts.Should().HaveCount(2);
        var updatedSource = savedCharts[0];
        updatedSource.IsReadOnly.Should().BeTrue();
        // Source chart keeps both Done tasks, removes Postponed
        updatedSource.Quadrants.UrgentImportant.Should().HaveCount(2);
        updatedSource.Quadrants.UrgentImportant.Should().Contain(i => i.Id == recurringDone.Id);
        updatedSource.Quadrants.UrgentImportant.Should().Contain(i => i.Id == normalDone.Id);

        // New chart gets postponed item (unchanged due date) + new occurrence of recurringDone
        newChart.Quadrants.UrgentImportant.Should().HaveCount(2);
        var carriedPostponed = newChart.Quadrants.UrgentImportant[0];
        carriedPostponed.Id.Should().Be(postponedItem.Id);
        carriedPostponed.Status.Should().Be(TodoItemStatus.Active);
        carriedPostponed.IsStarted.Should().BeFalse();
        (carriedPostponed.DueDate is DueDate { Date: { Year: 2026, Month: 12, Day: 30 } }).Should().BeTrue();

        var nextOccurrence = newChart.Quadrants.UrgentImportant[1];
        nextOccurrence.Id.Should().NotBe(recurringDone.Id);
        nextOccurrence.Title.Should().Be("Monthly payroll");
        nextOccurrence.Description.Should().Be("Submit hours");
        nextOccurrence.Status.Should().Be(TodoItemStatus.Active);
        nextOccurrence.IsStarted.Should().BeFalse();
        var nextDue = nextOccurrence.DueDate is DueDate nd ? nd : throw new InvalidOperationException();
        nextDue.Date.Should().Be(new DateOnly(2027, 1, 21));
        var nextRec = nextDue.Recurrence is RecurrenceRule nr ? nr : throw new InvalidOperationException();
        nextRec.Should().Be(recurringRule);
    }
}
