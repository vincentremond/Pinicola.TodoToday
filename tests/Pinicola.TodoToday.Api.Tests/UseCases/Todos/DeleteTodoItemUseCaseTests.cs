using System.Collections.Immutable;
using Pinicola.TodoToday.Domain.Models;
using Pinicola.TodoToday.Domain.Models.Monads;
using Pinicola.TodoToday.Domain.Services;
using Pinicola.TodoToday.Domain.UseCases.Todos;

namespace Pinicola.TodoToday.Api.Tests.UseCases.Todos;

[TestFixture]
public class DeleteTodoItemUseCaseTests
{
    [Test]
    public async Task ExecuteAsync_WhenChartDoesNotExist_ReturnsChartNotFound()
    {
        // Arrange
        var storageMock = StrictMock.For<IChartStorageService>();
        var sut = new DeleteTodoItemUseCase(storageMock.Object);
        var chartId = Guid.NewGuid();
        storageMock.Setup(s => s.GetChartAsync(chartId, CancellationToken.None)).ReturnsAsync((Chart?)null);

        // Act
        var result = await sut.ExecuteAsync(chartId, Guid.NewGuid(), CancellationToken.None);

        // Assert
        (result is DeleteTodoItemResult.ChartNotFound).Should().BeTrue();
    }

    [Test]
    public async Task ExecuteAsync_WhenItemDoesNotExist_ReturnsItemNotFound()
    {
        // Arrange
        var storageMock = StrictMock.For<IChartStorageService>();
        var sut = new DeleteTodoItemUseCase(storageMock.Object);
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
        var result = await sut.ExecuteAsync(chartId, Guid.NewGuid(), CancellationToken.None);

        // Assert
        (result is DeleteTodoItemResult.ItemNotFound).Should().BeTrue();
    }

    [Test]
    public async Task ExecuteAsync_WhenValid_RemovesItemAndSaves()
    {
        // Arrange
        var storageMock = StrictMock.For<IChartStorageService>();
        var sut = new DeleteTodoItemUseCase(storageMock.Object);
        var chartId = Guid.NewGuid();
        var itemId = Guid.NewGuid();
        var now = DateTimeOffset.UtcNow;
        var item = new TodoItem
        {
            Id = itemId,
            Title = "To Delete",
            Description = string.Empty,
            DueDate = None.Value,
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

        // Act
        var result = await sut.ExecuteAsync(chartId, itemId, CancellationToken.None);

        // Assert
        (result is DeleteTodoItemResult.Success).Should().BeTrue();

        storageMock.Verify(s => s.SaveChartAsync(
            It.Is<Chart>(c => c.Quadrants.UrgentImportant.IsEmpty),
            CancellationToken.None), Times.Once);
    }
}
