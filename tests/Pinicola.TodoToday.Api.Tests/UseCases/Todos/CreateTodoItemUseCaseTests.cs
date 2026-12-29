using System.Collections.Immutable;
using Pinicola.TodoToday.Domain.Models;
using Pinicola.TodoToday.Domain.Models.Monads;
using Pinicola.TodoToday.Domain.Services;
using Pinicola.TodoToday.Domain.UseCases.Todos;

namespace Pinicola.TodoToday.Api.Tests.UseCases.Todos;

[TestFixture]
public class CreateTodoItemUseCaseTests
{
    [Test]
    public async Task ExecuteAsync_WhenChartDoesNotExist_ReturnsChartNotFound()
    {
        // Arrange
        var storageMock = StrictMock.For<IChartStorageService>();
        var sut = new CreateTodoItemUseCase(storageMock.Object);
        var chartId = Guid.NewGuid();
        storageMock.Setup(s => s.GetChartAsync(chartId, CancellationToken.None)).ReturnsAsync((Chart?)null);
        var request = new CreateTodoItemRequest
        {
            Title = "Task",
            DueDate = None.Value,
            Quadrant = QuadrantType.UrgentImportant,
        };

        // Act
        var result = await sut.ExecuteAsync(chartId, request, CancellationToken.None);

        // Assert
        (result is CreateTodoItemResult.ChartNotFound).Should().BeTrue();
    }

    [Test]
    public async Task ExecuteAsync_WhenQuadrantIsInvalid_ReturnsInvalidQuadrant()
    {
        // Arrange
        var storageMock = StrictMock.For<IChartStorageService>();
        var sut = new CreateTodoItemUseCase(storageMock.Object);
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
        var request = new CreateTodoItemRequest
        {
            Title = "Task",
            DueDate = None.Value,
            Quadrant = (QuadrantType)999,
        };

        // Act
        var result = await sut.ExecuteAsync(chartId, request, CancellationToken.None);

        // Assert
        (result is CreateTodoItemResult.InvalidQuadrant).Should().BeTrue();
    }

    [Test]
    public async Task ExecuteAsync_WhenValid_AddsItemAndSavesChart()
    {
        // Arrange
        var storageMock = StrictMock.For<IChartStorageService>();
        var sut = new CreateTodoItemUseCase(storageMock.Object);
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
        storageMock.Setup(s => s.SaveChartAsync(It.IsAny<Chart>(), CancellationToken.None)).ReturnsAsync((Chart c, CancellationToken _) => c);
        var request = new CreateTodoItemRequest
        {
            Title = "Buy Milk",
            Description = "2% organic milk",
            DueDate = new DueDate { Date = new DateOnly(2026, 12, 31), Recurrence = None.Value },
            Quadrant = QuadrantType.UrgentImportant,
        };

        // Act
        var result = await sut.ExecuteAsync(chartId, request, CancellationToken.None);

        // Assert
        (result is CreateTodoItemResult.Success).Should().BeTrue();
        if (result is CreateTodoItemResult.Success(var item))
        {
            item.Title.Should().Be("Buy Milk");
            item.Description.Should().Be("2% organic milk");
            (item.DueDate is DueDate { Date: { Year: 2026, Month: 12, Day: 31 } }).Should().BeTrue();
            item.Status.Should().Be(TodoItemStatus.Active);
        }

        storageMock.Verify(
            s => s.SaveChartAsync(
                It.Is<Chart>(c => c.Quadrants.UrgentImportant.Count == 1 && c.Quadrants.UrgentImportant[0].Title == "Buy Milk"),
                CancellationToken.None
            ),
            Times.Once
        );
    }

    [Test]
    public async Task ExecuteAsync_AppendsNewItemAtEndOfQuadrantList()
    {
        // Arrange
        var storageMock = StrictMock.For<IChartStorageService>();
        var sut = new CreateTodoItemUseCase(storageMock.Object);
        var chartId = Guid.NewGuid();
        var now = DateTimeOffset.UtcNow;
        var activeItem = new TodoItem
        {
            Id = Guid.NewGuid(),
            Title = "Active Task",
            Description = string.Empty,
            DueDate = None.Value,
            Status = TodoItemStatus.Active,
            SortOrder = 0,
            CreatedAt = now,
            UpdatedAt = now,
            IsStarted = false,
        };
        var postponedItem = new TodoItem
        {
            Id = Guid.NewGuid(),
            Title = "Postponed Task",
            Description = string.Empty,
            DueDate = None.Value,
            Status = TodoItemStatus.Postponed,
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
                UrgentImportant = ImmutableList.Create(activeItem, postponedItem),
                ImportantNotUrgent = ImmutableList<TodoItem>.Empty,
                UrgentNotImportant = ImmutableList<TodoItem>.Empty,
                NotUrgentNotImportant = ImmutableList<TodoItem>.Empty,
                Inbox = ImmutableList<TodoItem>.Empty,
            },
        };
        storageMock.Setup(s => s.GetChartAsync(chartId, CancellationToken.None)).ReturnsAsync(chart);
        storageMock.Setup(s => s.SaveChartAsync(It.IsAny<Chart>(), CancellationToken.None)).ReturnsAsync((Chart c, CancellationToken _) => c);
        var request = new CreateTodoItemRequest
        {
            Title = "New Active Task",
            DueDate = None.Value,
            Quadrant = QuadrantType.UrgentImportant,
        };

        // Act
        var result = await sut.ExecuteAsync(chartId, request, CancellationToken.None);

        // Assert
        (result is CreateTodoItemResult.Success).Should().BeTrue();
        storageMock.Verify(
            s => s.SaveChartAsync(
                It.Is<Chart>(c =>
                    c.Quadrants.UrgentImportant.Count == 3 &&
                    c.Quadrants.UrgentImportant[0].Title == "Active Task" &&
                    c.Quadrants.UrgentImportant[1].Title == "Postponed Task" &&
                    c.Quadrants.UrgentImportant[2].Title == "New Active Task"
                ),
                CancellationToken.None
            ),
            Times.Once
        );
    }
}
