using System.Collections.Immutable;
using Pinicola.TodoToday.Domain.Models;
using Pinicola.TodoToday.Domain.Models.Monads;
using Pinicola.TodoToday.Domain.Services;
using Pinicola.TodoToday.Domain.UseCases.Todos;

namespace Pinicola.TodoToday.Api.Tests.UseCases.Todos;

[TestFixture]
public class UpdateTodoItemUseCaseTests
{
    [Test]
    public async Task ExecuteAsync_WhenChartDoesNotExist_ReturnsChartNotFound()
    {
        // Arrange
        var storageMock = StrictMock.For<IChartStorageService>();
        var sut = new UpdateTodoItemUseCase(storageMock.Object);
        var chartId = Guid.NewGuid();
        storageMock.Setup(s => s.GetChartAsync(chartId, CancellationToken.None)).ReturnsAsync((Chart?)null);

        // Act
        var result = await sut.ExecuteAsync(chartId, Guid.NewGuid(), new UpdateTodoItemRequest(), CancellationToken.None);

        // Assert
        (result is UpdateTodoItemResult.ChartNotFound).Should().BeTrue();
    }

    [Test]
    public async Task ExecuteAsync_WhenItemDoesNotExist_ReturnsItemNotFound()
    {
        // Arrange
        var storageMock = StrictMock.For<IChartStorageService>();
        var sut = new UpdateTodoItemUseCase(storageMock.Object);
        var chartId = Guid.NewGuid();
        var now = DateTimeOffset.UtcNow;
        var chart = new Chart
        {
            Id = chartId,
            Name = "Test",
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
        storageMock.Setup(s => s.GetChartAsync(chartId, CancellationToken.None)).ReturnsAsync(chart);

        // Act
        var result = await sut.ExecuteAsync(chartId, Guid.NewGuid(), new UpdateTodoItemRequest(), CancellationToken.None);

        // Assert
        (result is UpdateTodoItemResult.ItemNotFound).Should().BeTrue();
    }

    [Test]
    public async Task ExecuteAsync_WhenValid_UpdatesItemPropertiesAndSaves()
    {
        // Arrange
        var storageMock = StrictMock.For<IChartStorageService>();
        var sut = new UpdateTodoItemUseCase(storageMock.Object);
        var chartId = Guid.NewGuid();
        var itemId = Guid.NewGuid();
        var now = DateTimeOffset.UtcNow;
        var item = new TodoItem
        {
            Id = itemId,
            Title = "Old Title",
            Description = "Old Description",
            DueDate = None.Value,
            Status = TodoItemStatus.Active,
            SortOrder = 0,
            CreatedAt = now,
            UpdatedAt = now,
            IsStarted = true,
        };
        var chart = new Chart
        {
            Id = chartId,
            Name = "Test",
            CreatedAt = now,
            UpdatedAt = now,
            IsReadOnly = false,
            Quadrants = new Quadrants
            {
                UrgentImportant = ImmutableList.Create(item),
                ImportantNotUrgent = ImmutableList<TodoItem>.Empty,
                UrgentNotImportant = ImmutableList<TodoItem>.Empty,
                NotUrgentNotImportant = ImmutableList<TodoItem>.Empty,
                Inbox = ImmutableList<TodoItem>.Empty,
            },
        };
        storageMock.Setup(s => s.GetChartAsync(chartId, CancellationToken.None)).ReturnsAsync(chart);
        storageMock.Setup(s => s.SaveChartAsync(It.IsAny<Chart>(), CancellationToken.None)).ReturnsAsync((Chart c, CancellationToken _) => c);
        var request = new UpdateTodoItemRequest
        {
            Title = "New Title",
            Description = "Updated Description",
            DueDate = new DueDate { Date = new DateOnly(2026, 12, 31), Recurrence = None.Value },
            Status = TodoItemStatus.Done,
        };

        // Act
        var result = await sut.ExecuteAsync(chartId, itemId, request, CancellationToken.None);

        // Assert
        (result is UpdateTodoItemResult.Success).Should().BeTrue();
        if (result is UpdateTodoItemResult.Success(var updated))
        {
            updated.Title.Should().Be("New Title");
            updated.Description.Should().Be("Updated Description");
            (updated.DueDate is DueDate { Date: { Year: 2026, Month: 12, Day: 31 } }).Should().BeTrue();
            updated.Status.Should().Be(TodoItemStatus.Done);
            updated.IsStarted.Should().BeFalse();
        }

        storageMock.Verify(
            s => s.SaveChartAsync(
                It.Is<Chart>(c => c.Quadrants.UrgentImportant[0].Title == "New Title" &&
                                  c.Quadrants.UrgentImportant[0].Description == "Updated Description" &&
                                  Equals(c.Quadrants.UrgentImportant[0].DueDate.Value, request.DueDate) &&
                                  c.Quadrants.UrgentImportant[0].Status == TodoItemStatus.Done &&
                                  c.Quadrants.UrgentImportant[0].IsStarted == false),
                CancellationToken.None
            ),
            Times.Once
        );
    }

    [Test]
    public async Task ExecuteAsync_WhenStatusChangedToPostponed_PreservesItemOrderInQuadrantList()
    {
        // Arrange
        var storageMock = StrictMock.For<IChartStorageService>();
        var sut = new UpdateTodoItemUseCase(storageMock.Object);
        var chartId = Guid.NewGuid();
        var item1Id = Guid.NewGuid();
        var item2Id = Guid.NewGuid();
        var now = DateTimeOffset.UtcNow;
        var item1 = new TodoItem
        {
            Id = item1Id,
            Title = "First Task",
            Description = string.Empty,
            DueDate = None.Value,
            Status = TodoItemStatus.Active,
            SortOrder = 0,
            CreatedAt = now,
            UpdatedAt = now,
            IsStarted = false,
        };
        var item2 = new TodoItem
        {
            Id = item2Id,
            Title = "Second Task",
            Description = string.Empty,
            DueDate = None.Value,
            Status = TodoItemStatus.Active,
            SortOrder = 1,
            CreatedAt = now,
            UpdatedAt = now,
            IsStarted = false,
        };
        var chart = new Chart
        {
            Id = chartId,
            Name = "Test",
            CreatedAt = now,
            UpdatedAt = now,
            IsReadOnly = false,
            Quadrants = new Quadrants
            {
                UrgentImportant = ImmutableList.Create(item1, item2),
                ImportantNotUrgent = ImmutableList<TodoItem>.Empty,
                UrgentNotImportant = ImmutableList<TodoItem>.Empty,
                NotUrgentNotImportant = ImmutableList<TodoItem>.Empty,
                Inbox = ImmutableList<TodoItem>.Empty,
            },
        };
        storageMock.Setup(s => s.GetChartAsync(chartId, CancellationToken.None)).ReturnsAsync(chart);
        storageMock.Setup(s => s.SaveChartAsync(It.IsAny<Chart>(), CancellationToken.None)).ReturnsAsync((Chart c, CancellationToken _) => c);
        var request = new UpdateTodoItemRequest { Status = TodoItemStatus.Postponed };

        // Act - Postpone the first item
        var result = await sut.ExecuteAsync(chartId, item1Id, request, CancellationToken.None);

        // Assert
        (result is UpdateTodoItemResult.Success).Should().BeTrue();
        storageMock.Verify(
            s => s.SaveChartAsync(
                It.Is<Chart>(c => c.Quadrants.UrgentImportant[0].Id == item1Id && c.Quadrants.UrgentImportant[0].Status == TodoItemStatus.Postponed &&
                                  c.Quadrants.UrgentImportant[1].Id == item2Id
                ),
                CancellationToken.None
            ),
            Times.Once
        );
    }

    [Test]
    public async Task ExecuteAsync_WhenClearDueDateIsTrue_ClearsExistingDueDate()
    {
        // Arrange
        var storageMock = StrictMock.For<IChartStorageService>();
        var sut = new UpdateTodoItemUseCase(storageMock.Object);
        var chartId = Guid.NewGuid();
        var itemId = Guid.NewGuid();
        var now = DateTimeOffset.UtcNow;
        var item = new TodoItem
        {
            Id = itemId,
            Title = "Task with due date",
            Description = "Notes",
            DueDate = new DueDate
            {
                Date = new DateOnly(2026, 12, 31),
                Recurrence = new RecurrenceRule { Pattern = RecurrencePattern.Daily, Interval = 1, Offset = null },
            },
            Status = TodoItemStatus.Active,
            SortOrder = 0,
            CreatedAt = now,
            UpdatedAt = now,
            IsStarted = false,
        };
        var chart = new Chart
        {
            Id = chartId,
            Name = "Test",
            CreatedAt = now,
            UpdatedAt = now,
            IsReadOnly = false,
            Quadrants = new Quadrants
            {
                UrgentImportant = ImmutableList.Create(item),
                ImportantNotUrgent = ImmutableList<TodoItem>.Empty,
                UrgentNotImportant = ImmutableList<TodoItem>.Empty,
                NotUrgentNotImportant = ImmutableList<TodoItem>.Empty,
                Inbox = ImmutableList<TodoItem>.Empty,
            },
        };
        storageMock.Setup(s => s.GetChartAsync(chartId, CancellationToken.None)).ReturnsAsync(chart);
        storageMock.Setup(s => s.SaveChartAsync(It.IsAny<Chart>(), CancellationToken.None)).ReturnsAsync((Chart c, CancellationToken _) => c);
        var request = new UpdateTodoItemRequest { ClearDueDate = true };

        // Act
        var result = await sut.ExecuteAsync(chartId, itemId, request, CancellationToken.None);

        // Assert
        (result is UpdateTodoItemResult.Success).Should().BeTrue();
        if (result is UpdateTodoItemResult.Success(var updated))
        {
            (updated.DueDate is None).Should().BeTrue();
            updated.Description.Should().Be("Notes");
        }
    }
}
